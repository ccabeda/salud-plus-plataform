using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.Interfaces.IService;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Appointments.Handlers
{
    public class DeleteAppointmentHandler : IDeleteAppointmentHandler
    {
        private readonly IRepositoryAppointmentCommand _command;
        private readonly IRepositoryAppointmentQuery _query;
        private readonly IMicroserviceUser _microserviceUser;
        private readonly IDateTimeProvider _dateTimeProvider;

        public DeleteAppointmentHandler(
            IRepositoryAppointmentCommand command,
            IRepositoryAppointmentQuery query,
            IMicroserviceUser microserviceUser,
            IDateTimeProvider dateTimeProvider)
        {
            _command = command;
            _query = query;
            _microserviceUser = microserviceUser;
            _dateTimeProvider = dateTimeProvider;
        }
        public async Task DeleteAppointmentAsync(Guid appointmentId, CancellationToken ct = default)
        {
            if (appointmentId == Guid.Empty)
                throw new ArgumentException("El Id del turno es invalido");

            var appointment = await _query.GetByIdAsync(appointmentId, ct);

            if (appointment is null)
                throw new KeyNotFoundException("Turno no encontrado");

            if (appointment.Session is not null)
                throw new InvalidOperationException("No se puede eliminar un turno que ya tiene una sesion asignada");

            if (appointment.Asistence == true)
                throw new InvalidOperationException("No se puede eliminar un turno que ya fue asistido");

            _command.Delete(appointment);
            await _command.Save(ct);

            TimeSpan diferenceTime = appointment.StartAt - _dateTimeProvider.UtcNow;

            if (diferenceTime.TotalHours <= 24) 
            {
                var patientData = await _microserviceUser.GetPatientDataFromPatientsIdsAsync(new List<int> { appointment.PatientId });
                var patient = patientData.FirstOrDefault()
                    ?? throw new InvalidOperationException("No se pudo obtener la informacion del paciente.");

                var level = patient.Level;

                if (level == PatientLevelsEnums.Bronze.ToString() || level == PatientLevelsEnums.Silver.ToString()) 
                {
                    await _microserviceUser.AddPointsToPatientByIdAsync(appointment.PatientId, -10);
                }
            }
        }
    }
}
