using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.Interfaces.IService;
using Application.UseCases._Appointment.Commands;
using Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases._Appointment.Handlers
{
    public class RescheduleAppointmentHandler : IRescheduleAppointmentHandler
    {
        private readonly IRepositoryAppointmentQuery _query;
        private readonly IRepositoryAppointmentCommand _command;
        private readonly IRepositoryAgendaQuery _agendaQuery;
        private readonly IMicroserviceUser _microserviceUser;

        public RescheduleAppointmentHandler(
            IRepositoryAppointmentQuery query,
            IRepositoryAppointmentCommand command,
            IRepositoryAgendaQuery agendaQuery,
            IMicroserviceUser microserviceUser)
        {
            _query = query;
            _command = command;
            _agendaQuery = agendaQuery;
            _microserviceUser = microserviceUser;
        }
        public async Task RescheduleAsync(RescheduleAppointmentCommand command, CancellationToken ct = default)
        {
            if (command.AppointmentId == Guid.Empty)
                throw new Exception("El Id del turno es inválido");

            if (command.StartAt >= command.EndAt)
                throw new Exception("La fecha de inicio debe ser menor a la fecha de fin");

            if (command.StartAt <= DateTime.UtcNow)
                throw new Exception("No se puede reagendar un turno para una fecha pasada");

            var appointment = await _query.GetByIdAsync(command.AppointmentId, ct);

            if (appointment is null)
                throw new Exception("El turno no existe");

            if (appointment.Asistence)
                throw new Exception("No se puede reagendar un turno que ya fue asistido");

            if (appointment.Session is not null)
                throw new Exception("No se puede reagendar un turno que ya tiene una sesion asignada");

            var professionalWorks = await _agendaQuery.ProfessionalWorksAtAsync(
                appointment.ProfessionalId,
                command.StartAt,
                command.EndAt,
                ct);

            if (!professionalWorks)
                throw new Exception("El profesional no trabaja en ese dia u horario");

            var overlapping = await _query.GetOverlappingAppointmentAsync(appointment.ProfessionalId, command.StartAt, command.EndAt, ct);

            if (overlapping is not null && overlapping.Id != appointment.Id)
                throw new Exception("El profesional ya tiene un turno en ese horario");

            var patientOverlapping = await _query.GetOverlappingAppointmentForPatientAsync(appointment.PatientId, command.StartAt, command.EndAt, ct);

            if (patientOverlapping is not null && patientOverlapping.Id != appointment.Id)
                throw new Exception("El paciente ya tiene un turno en ese horario");

            TimeSpan diferenceTime = appointment.StartAt - DateTime.UtcNow;

            appointment.StartAt = command.StartAt;
            appointment.EndAt = command.EndAt;

            _command.Update(appointment);
            await _command.Save(ct);

            if (diferenceTime.TotalHours <= 24)
            {
                var patientData = await _microserviceUser.GetPatientDataFromPatientsIdsAsync(new List<int> { appointment.PatientId });
                var level = patientData[0].Level;

                if (level == PatientLevelsEnums.Bronze.ToString() || level == PatientLevelsEnums.Silver.ToString())
                {
                    await _microserviceUser.AddPointsToPatientByIdAsync(appointment.PatientId, -10);
                }
            }
        }
    }
}
