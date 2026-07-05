using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IService;

namespace Application.UseCases._Appointment.Handlers
{
    public class MarkTodayAppointmentsAsAssistedHandler : IMarkTodayAppointmentsAsAssistedHandler
    {
        private readonly IRepositoryAppointmentCommand _repositoryAppointmentCommand;
        private readonly IMicroserviceUser _microserviceUser;

        public MarkTodayAppointmentsAsAssistedHandler(IRepositoryAppointmentCommand repositoryAppointmentCommand, IMicroserviceUser microserviceUser)
        {
            _repositoryAppointmentCommand = repositoryAppointmentCommand;
            _microserviceUser = microserviceUser;
        }

        public async Task<string> HandleAsync(int userId, CancellationToken ct)
        {
            var patient = await _microserviceUser.GetPatientPointsByUserIdAsync(userId);
            var appointmentsAffected = await _repositoryAppointmentCommand.MarkTodayAppointmentsAsAssistedByPatientId(patient.PatientId, ct);

            if(appointmentsAffected == (0,0)) { return "No tiene turnos hoy"; }

            var appointmentsInTimePoints = 15 * appointmentsAffected.appointmentsAfter;
            var apponitmentsPastTimePoints = 10 * appointmentsAffected.appointmentsBefore;

            var totalPoints = appointmentsInTimePoints + apponitmentsPastTimePoints;
            try
            {
                await _microserviceUser.AddPointsToPatientByIdAsync(patient.PatientId, totalPoints);
            }
            catch
            {
                return "Asistencias marcadas, no se pudieron asignar los puntos de logro";
            }
            return "Asistencias marcadas exitosamente";
        }
    }
}
