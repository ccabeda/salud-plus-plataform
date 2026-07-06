using Application.Interfaces.IRepository.IQuery;
using Application.Interfaces.IService;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Queries
{
    public class RepositorySessionQuery : IRepositorySessionQuery
    {
        private readonly AppDbContext _context;
        private readonly IDateTimeProvider _dateTimeProvider;

        public RepositorySessionQuery(AppDbContext context, IDateTimeProvider dateTimeProvider)
        {
            _context = context;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<SessionEnums.Disciplines> GetSessionDisciplineByProfessionalId(int professionalId, CancellationToken ct)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Session)
                .Where(a => a.ProfessionalId == professionalId && a.Session != null)
                .FirstOrDefaultAsync(ct);

            if (appointment?.Session is null)
            {
                throw new InvalidOperationException("El profesional no tiene sesiones registradas.");
            }

            return appointment.Session.Discipline;
        }

        public async Task<int> GetWorseCountInLastThreeSessionsAsync(int patientId) 
        {
            var count = await _context.Sessions
                .Where(s => s.Appointment.PatientId == patientId)
                .OrderByDescending(s => s.Appointment.StartAt)
                .Take(3)
                .CountAsync(s => s.GeneralEvolution == SessionEnums.GeneralEvolution.Worsens);

            return count;
        }

        public async Task<List<(int PatientId, Session? Session)>> GetLastSessionForAllPatientsAsync(CancellationToken ct)
        {
            var result = await _context.Appointments
                .AsNoTracking()
                .Where(a => a.Session != null && a.StartAt <= _dateTimeProvider.UtcNow && a.Session.MotivationalMessage == false)
                .Include(a => a.Session)
                .GroupBy(a => a.PatientId)
                .Select(g => new
                {
                    PatientId = g.Key,
                    LastSession = g.OrderByDescending(a => a.StartAt).Select(a => a.Session).FirstOrDefault()
                }).ToListAsync(ct);

            return result
                .Where(r => r.LastSession != null)
                .Select(r => (r.PatientId, r.LastSession))
                .ToList();
        }
    }
}
