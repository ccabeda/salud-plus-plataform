using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IService;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Commands
{
    public class RepositoryAppointmentCommand : IRepositoryAppointmentCommand
    {
        private readonly AppDbContext _context;
        private readonly IDateTimeProvider _dateTimeProvider;

        public RepositoryAppointmentCommand(AppDbContext context, IDateTimeProvider dateTimeProvider)
        {
            _context = context;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<Guid> Add(Appointment appointment, CancellationToken cancellationToken = default)
        {
            await _context.Appointments.AddAsync(appointment, cancellationToken);
            await this.Save(cancellationToken);
            return appointment.Id;
        }

        public void Update(Appointment appointment)
        {
            _context.Appointments.Update(appointment);
        }

        public void Delete(Appointment appointment)
        {
            _context.Appointments.Remove(appointment);
        }

        public async Task Save(CancellationToken cancellationToken = default)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<(int appointmentsBefore, int appointmentsAfter)> MarkTodayAppointmentsAsAssistedByPatientId(int patientId, CancellationToken ct)
        {
            var today = _dateTimeProvider.LocalNow.Date;
            var now = _dateTimeProvider.LocalNow;

            var affectedAppointments = await _context.Appointments
                .Where(a => a.PatientId == patientId)
                .Where(a => a.StartAt.Date == today)
                .Where(a => a.Asistence == false)
                .Select(a => new { a.Id, a.StartAt }) 
                .ToListAsync(ct);

            if (!affectedAppointments.Any())
            {
                return (0,0);
            }

            int appointmentsBefore = affectedAppointments.Count(a => a.StartAt < now);
            int appointmentsAfter = affectedAppointments.Count(a => a.StartAt >= now);

            var idsToModify = affectedAppointments.Select(a => a.Id).ToList();

            await _context.Appointments
                .Where(a => idsToModify.Contains(a.Id))
                .ExecuteUpdateAsync(setters => setters
                .SetProperty(a => a.Asistence, true)
                .SetProperty(a => a.Checked, true), ct);

            return (appointmentsBefore, appointmentsAfter);
        }

        public async Task MarkAppointmentsAsChecked(List<Guid> appointments, CancellationToken ct)
        {
            await _context.Appointments
                .Where(a => appointments.Contains(a.Id))
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(a => a.Checked, true), ct);
        }
    }
}
