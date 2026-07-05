using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.Interfaces.IService;
using Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases._Appointment.Handlers
{
    public class DeleteAppointmentHandler : IDeleteAppointmentHandler
    {
        private readonly IRepositoryAppointmentCommand _command;
        private readonly IRepositoryAppointmentQuery _query;
        private readonly IMicroserviceUser _microserviceUser;

        public DeleteAppointmentHandler(IRepositoryAppointmentCommand command, IRepositoryAppointmentQuery query, IMicroserviceUser microserviceUser)
        {
            _command = command;
            _query = query;
            _microserviceUser = microserviceUser;
        }
        public async Task DeleteAppointmentAsync(Guid appointmentId, CancellationToken ct = default)
        {
            if (appointmentId == Guid.Empty)
                throw new Exception("El Id del turno es inválido");

            var appointment = await _query.GetByIdAsync(appointmentId, ct);

            if (appointment is null)
                throw new Exception("Turno no encontrado");

            if (appointment.Session is not null)
                throw new Exception("No se puede eliminar un turno que ya tiene una sesion asignada");

            if (appointment.Asistence == true)
                throw new Exception("No se puede eliminar un turno que ya fue asistido");

            _command.Delete(appointment);
            await _command.Save(ct);

            TimeSpan diferenceTime = appointment.StartAt - DateTime.UtcNow;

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
