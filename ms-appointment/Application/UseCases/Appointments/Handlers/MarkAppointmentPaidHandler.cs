using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.Interfaces.IService;

namespace Application.UseCases.Appointments.Handlers
{
    public class MarkAppointmentPaidHandler : IMarkAppointmentPaidHandler
    {
        private readonly IRepositoryAppointmentQuery _queryRepository;
        private readonly IRepositoryAppointmentCommand _commandRepository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public MarkAppointmentPaidHandler(
            IRepositoryAppointmentQuery queryRepository,
            IRepositoryAppointmentCommand commandRepository,
            IDateTimeProvider dateTimeProvider)
        {
            _queryRepository = queryRepository;
            _commandRepository = commandRepository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task MarkPaidAsync(Guid appointmentId, DateTime? paidAt, CancellationToken ct)
        {
            if (appointmentId == Guid.Empty)
                throw new ArgumentException("El id del turno es inválido.");

            var appointment = await _queryRepository.GetByIdAsync(appointmentId, ct);

            if (appointment is null)
                throw new KeyNotFoundException("El turno no existe.");

            if (appointment.IsSpecialAppointment)
                throw new ArgumentException("Un turno especial no se puede marcar como pagado.");

            if (appointment.IsPaid)
                throw new ArgumentException("El turno ya fue pagado.");

            appointment.IsPaid = true;
            appointment.PaidAt = paidAt ?? _dateTimeProvider.UtcNow;

            _commandRepository.Update(appointment);
            await _commandRepository.Save(ct);
        }
    }
}
