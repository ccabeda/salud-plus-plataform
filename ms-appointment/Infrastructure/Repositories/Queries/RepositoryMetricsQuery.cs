using Application.Interfaces.IRepository.IQuery;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Queries
{
    public class RepositoryMetricsQuery : IRepositoryMetricsQuery
    {
        private readonly AppDbContext _context;

        public RepositoryMetricsQuery(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<KinesiologyMetric>> GetKinesiologyMetricsWithSessionAndAppointmentAsync(int patientId, int professionalId, CancellationToken ct)
        {
            return await _context.KinesiologyMetrics
                .AsNoTracking()
                .Include(m => m.Session) 
                    .ThenInclude(s => s.Appointment) 
                .Where(m => m.Session.Appointment.PatientId == patientId &&
                            m.Session.Appointment.ProfessionalId == professionalId)
                .OrderBy(m => m.Session.Appointment.StartAt)
                .ToListAsync(ct);
        }

        public async Task<List<SpeechTherapyMetric>> GetSpeechMetricsWithSessionAndAppointmentAsync(int patientId, int professionalId, CancellationToken ct)
        {
            return await _context.SpeechTherapyMetrics
                .AsNoTracking()
                .Include(m => m.Session)
                    .ThenInclude(s => s.Appointment)
                .Where(m => m.Session.Appointment.PatientId == patientId &&
                            m.Session.Appointment.ProfessionalId == professionalId)
                .OrderBy(m => m.Session.Appointment.StartAt)
                .ToListAsync(ct);
        }
        public async Task<List<OccupationalTherapyMetric>> GetOccupationalMetricsWithSessionAndAppointmentAsync(int patientId, int professionalId, CancellationToken ct)
        {
            return await _context.OccupationalTherapyMetrics
                .AsNoTracking()
                .Include(m => m.Session)
                    .ThenInclude(s => s.Appointment)
                .Where(m => m.Session.Appointment.PatientId == patientId &&
                            m.Session.Appointment.ProfessionalId == professionalId)
                .OrderBy(m => m.Session.Appointment.StartAt)
                .ToListAsync(ct);
        }
        public async Task<List<PsychologyMetric>> GetPsychologyMetricsWithSessionAndAppointmentAsync(int patientId, int professionalId, CancellationToken ct)
        {
            return await _context.PsychologyMetrics
                .AsNoTracking()
                .Include(m => m.Session)
                    .ThenInclude(s => s.Appointment)
                .Where(m => m.Session.Appointment.PatientId == patientId &&
                            m.Session.Appointment.ProfessionalId == professionalId)
                .OrderBy(m => m.Session.Appointment.StartAt)
                .ToListAsync(ct);
        }
    }
}
