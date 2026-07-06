using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.Interfaces.IService;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Appointments.Handlers
{
    public class MarkAppointmentAssistanceHandler : IMarkAppointmentAssistanceHandler
    {
        private readonly IRepositoryAppointmentQuery _appointmentQueryRepository;
        private readonly IRepositoryAppointmentCommand _appointmentCommandRepository;
        private readonly IMicroserviceUser _microserviceUser;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly ILogger<MarkAppointmentAssistanceHandler> _logger;

        public MarkAppointmentAssistanceHandler(
            IRepositoryAppointmentQuery appointmentQueryRepository,
            IRepositoryAppointmentCommand appointmentCommandRepository,
            IMicroserviceUser microserviceUser,
            IDateTimeProvider dateTimeProvider,
            ILogger<MarkAppointmentAssistanceHandler> logger)
        {
            _appointmentQueryRepository = appointmentQueryRepository;
            _appointmentCommandRepository = appointmentCommandRepository;
            _microserviceUser = microserviceUser;
            _dateTimeProvider = dateTimeProvider;
            _logger = logger;
        }

        public async Task MarkAssistanceAsync(Guid appointmentId, CancellationToken ct)
        {
            if (appointmentId == Guid.Empty)
                throw new ArgumentException("El id del turno es inválido.");

            var appointment = await _appointmentQueryRepository.GetByIdAsync(appointmentId, ct);

            if (appointment == null)
                throw new KeyNotFoundException("El turno no existe.");

            if (appointment.Asistence)
                throw new ArgumentException("La asistencia ya fue marcada.");

            var today = _dateTimeProvider.UtcNow.Date;
            if (appointment.StartAt.Date != today || appointment.EndAt.Date != today)
                throw new ArgumentException("Solo se puede marcar asistencia de turnos del día.");

            if (appointment.IsSpecialAppointment)
                throw new ArgumentException("Un bloqueo de horario no puede marcar asistencia.");

            appointment.Asistence = true;
            appointment.Checked = true;

            _appointmentCommandRepository.Update(appointment);
            await _appointmentCommandRepository.Save(ct);

            try
            {
                await _microserviceUser.AddPointsToPatientByIdAsync(appointment.PatientId, 10);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "No se pudieron asignar puntos al paciente {PatientId} del turno {AppointmentId}.", appointment.PatientId, appointment.Id);
            }
        }
    }
}
