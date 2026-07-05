using Application.Interfaces.IRepository.IQuery;
using Domain.Entities;
using Domain.Enum;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Queries
{
    public class RepositorySessionQuery : IRepositorySessionQuery
    {
        private readonly AppDbContext _context;

        public RepositorySessionQuery(AppDbContext context)
        {
            _context = context;
        }

        public async Task<SessionEnums.Disciplines> GetSessionDisciplineByProfessionalId(int professionalId, CancellationToken ct)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Session)
                .Where(a => a.ProfessionalId == professionalId && a.Session != null)
                .FirstOrDefaultAsync(ct);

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
                .Where(a => a.Session != null && a.StartAt <= DateTime.UtcNow && a.Session.MotivationalMessage == false)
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
