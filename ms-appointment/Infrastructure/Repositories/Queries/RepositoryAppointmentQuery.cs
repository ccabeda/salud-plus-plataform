using Application.DTOs;
using Application.Interfaces.IRepository.IQuery;
using Application.Interfaces.IService;
using Application.UseCases.Appointments.Queries;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using static Domain.Enums.SessionEnums;

namespace Infrastructure.Repositories.Queries
{
    public class RepositoryAppointmentQuery : IRepositoryAppointmentQuery
    {
        private readonly AppDbContext _context;
        private readonly IDateTimeProvider _dateTimeProvider;

        public RepositoryAppointmentQuery(AppDbContext context, IDateTimeProvider dateTimeProvider)
        {
            _context = context;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<bool> ExistAppointmentById(Guid id, CancellationToken ct = default) =>
            await _context.Appointments.AnyAsync(a => a.Id == id, ct);

        public async Task<bool> AppointmentAsistanceById(Guid id, CancellationToken ct = default) =>
            await _context.Appointments.AnyAsync(a => a.Id == id && a.Asistence == true, ct);

        public async Task<bool> AppointmentIsActiveById(Guid id, DateTime today, CancellationToken ct = default)
        {
            return await _context.Appointments.AnyAsync(a =>
                            a.Id == id && 
                            a.StartAt.Date == today &&
                            a.EndAt.Date == today
                            , ct);
        }

        public async Task<bool> ExistsOverlappingAppointmentAsync(int professionalId, DateTime startAt, DateTime endAt, CancellationToken ct)
        {
            return await _context.Appointments
                .AsNoTracking()
                .AnyAsync(a =>
                    a.ProfessionalId == professionalId &&
                    a.StartAt < endAt &&
                    startAt < a.EndAt,
                    ct);
        }

        public async Task<bool> ExistsOverlappingAppointmentForPatientAsync(int patientId, DateTime startAt, DateTime endAt, CancellationToken ct)
        {
            return await _context.Appointments
                .AsNoTracking()
                .AnyAsync(a =>
                    a.PatientId == patientId &&
                    a.StartAt < endAt &&
                    startAt < a.EndAt,
                    ct);
        }

        public async Task<Appointment?> GetOverlappingAppointmentAsync(int professionalId, DateTime startAt, DateTime endAt, CancellationToken ct)
        {
            return await _context.Appointments
                .AsNoTracking()
                .Where(a =>
                    a.ProfessionalId == professionalId &&
                    a.StartAt < endAt &&
                    startAt < a.EndAt)
                .OrderBy(a => a.StartAt)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<Appointment?> GetOverlappingAppointmentForPatientAsync(int patientId, DateTime startAt, DateTime endAt, CancellationToken ct)
        {
            return await _context.Appointments
                .AsNoTracking()
                .Where(a =>
                    a.PatientId == patientId &&
                    a.StartAt < endAt &&
                    startAt < a.EndAt)
                .OrderBy(a => a.StartAt)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<bool> HasAnyByPatientIdAsync(int patientId, CancellationToken ct)
        {
            return await _context.Appointments
                .AsNoTracking()
                .AnyAsync(a => a.PatientId == patientId, ct);
        }

        public async Task<bool> HasAnyByProfessionalIdAsync(int professionalId, CancellationToken ct)
        {
            return await _context.Appointments
                .AsNoTracking()
                .AnyAsync(a => a.ProfessionalId == professionalId, ct);
        }

        public async Task<List<Appointment>> GetActiveByPatientIdAsync(int patientId, CancellationToken ct)
        {
            return await _context.Appointments.AsNoTracking()
            .Where(a => a.PatientId == patientId && a.EndAt >= _dateTimeProvider.UtcNow && a.IsPaid == false)
            .OrderBy(a => a.StartAt)
            .ToListAsync(ct);
        }

        public async Task<List<Appointment>> GetActiveByProfessionalIdAsync(int professionalId, CancellationToken ct)
        {
            return await _context.Appointments.AsNoTracking()
                .Where(a => a.ProfessionalId == professionalId && a.EndAt >= _dateTimeProvider.UtcNow)
                .OrderBy(a => a.StartAt)
                .ToListAsync(ct);
        }

        public async Task<Appointment?> GetByIdAsync(Guid appointmentId, CancellationToken ct)
        {
            return await _context.Appointments.Include(a => a.Session).FirstOrDefaultAsync(a => a.Id == appointmentId, ct);
        }

        public async Task<List<Appointment>> GetByPatientIdAndDisciplineAsync(int patientId, Disciplines discipline, CancellationToken ct)
        {
            return await _context.Appointments
            .Include(a => a.Session)
            .AsNoTracking()
            .Where(a =>
                a.PatientId == patientId &&
                a.EndAt >= _dateTimeProvider.UtcNow &&
                a.Session != null &&
                a.Session.Discipline == discipline)
            .OrderBy(a => a.StartAt)
            .ToListAsync(ct);
        }

        public async Task<List<Appointment>> GetTodayByProfessionalIdAsync(int professionalId, CancellationToken ct)
        {
            var today = _dateTimeProvider.UtcNow.Date;
            var tomorrow = today.AddDays(1);

            var appointments = await _context.Appointments
                .Include(a => a.Session)
                .AsNoTracking()
                .Where(a =>
                    a.ProfessionalId == professionalId &&
                    a.StartAt >= today &&
                    a.StartAt < tomorrow)
                .OrderBy(a => a.StartAt)
                .ToListAsync(ct);

            foreach (var appointment in appointments.Where(appointment => appointment.Session is not null))
            {
                appointment.Session!.Appointment = null!;
            }

            return appointments;
        }

        public async Task<Appointment?> GetNextByPatientIdAsync(int patientId, CancellationToken ct)
        {
            return await _context.Appointments
                .Include(a => a.Session)
                .AsNoTracking()
                .Where(a =>
                    a.PatientId == patientId &&
                    a.StartAt >= _dateTimeProvider.UtcNow)
                .OrderBy(a => a.StartAt)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<List<Appointment>> GetNextByListPatientsIdsAsync(List<int> patientsIds, CancellationToken ct)
        {
            var appointmentIds = await _context.Appointments
                .AsNoTracking()
                .Where(a => patientsIds.Contains(a.PatientId) && a.StartAt >= _dateTimeProvider.UtcNow)
                .GroupBy(a => a.PatientId)
                .Select(g => g.OrderBy(a => a.StartAt).Select(a => a.Id).FirstOrDefault())
                .Where(id => id != default)
                .ToListAsync(ct);

            if (!appointmentIds.Any()) return new List<Appointment>();

            return await _context.Appointments
                .AsNoTracking()
                .Where(a => appointmentIds.Contains(a.Id))
                .OrderBy(a => a.StartAt)
                .ToListAsync(ct);
        }

        public async Task<List<Appointment>> GetAppointmentsForNotificationAsync(int inHowManyDays ,CancellationToken ct) 
        {
            var day = _dateTimeProvider.UtcNow.Date.AddDays(inHowManyDays);
            var nextDay = day.AddDays(1);

            return await _context.Appointments
                .AsNoTracking()
                .Where(a => a.StartAt >= day && a.StartAt <= nextDay)
                .ToListAsync(ct);
        }

        public async Task<List<Appointment>> GetByProfessionalsIdsAndMonthAsync(List<int> professionalsIds, GetActiveAppointmentsByDisciplineQuery query, CancellationToken ct)
        {
            DateTime today = _dateTimeProvider.UtcNow.Date;
            return await _context.Appointments
            .AsNoTracking()

            .Where(a => professionalsIds.Contains(a.ProfessionalId))
            .Where(a => (!query.PatientId.HasValue || a.PatientId == query.PatientId))

            .Where(a => a.StartAt.Year == query.Year && a.StartAt.Month == query.Month)
            .Where(a => a.StartAt >= today)

            .Where(a => (!query.StartAt.HasValue || a.StartAt >= query.StartAt.Value))
            .Where(a => (!query.EndAt.HasValue || a.StartAt <= query.EndAt.Value))

            .OrderBy(a => a.StartAt)
            .ToListAsync(ct);
        }
    
        public async Task<int> GetAppointmentsAmmountByPatientAndProfessionalIdAsync(int patientId, int professionalId, CancellationToken ct)
        {
            return await _context.Appointments
                .Where(a => a.PatientId == patientId)
                .Where(a => a.ProfessionalId == professionalId)
                .Where(a => a.PatientLevel == PatientLevelsEnums.Gold.ToString())
                .CountAsync(ct);
        }

        public async Task<bool> ExistAppointmentByPatientAndProfessionalIdsAsync(int patientId, int professionalId, CancellationToken ct) =>
            await _context.Appointments.AnyAsync(a => a.PatientId == patientId && a.ProfessionalId == professionalId, ct);

        public async Task<int> CountAbsencesByPatientIdExpired(int patientId, CancellationToken ct)
        {
            return await _context.Appointments
                .AsNoTracking()
                .CountAsync(a => a.PatientId == patientId && 
                a.Asistence == false && 
                a.EndAt < _dateTimeProvider.UtcNow, ct );
        }

        public async Task<List<SpecialAppointmentDto>> GetSpecialAppointmentsByProfessionalIdAsync(int professionalId, CancellationToken ct)
        {
            return await _context.Appointments
           .AsNoTracking()
           .Where(a =>
               a.ProfessionalId == professionalId &&
               a.IsSpecialAppointment &&
               a.EndAt >= _dateTimeProvider.UtcNow)
           .OrderBy(a => a.StartAt)
           .Select(a => new SpecialAppointmentDto
           {
               Id = a.Id,
               ProfessionalId = a.ProfessionalId,
               StartAt = a.StartAt,
               EndAt = a.EndAt,
               Reason = a.Reason
           })
           .ToListAsync(ct);
        }

        public async Task<List<ProfessionalMonthAppointmentsDto>> GetMonthlyAppointmentsByProfessionalIdAsync(int professionalId, int year, int month, CancellationToken ct)
        {
            return await _context.Appointments
           .AsNoTracking()
           .Where(a =>
               a.ProfessionalId == professionalId &&
               a.StartAt.Year == year &&
               a.StartAt.Month == month)
           .OrderBy(a => a.StartAt)
           .Select(a => new ProfessionalMonthAppointmentsDto
           {
               Id = a.Id,
               PatientId = a.PatientId,
               ProfessionalId = a.ProfessionalId,
               StartAt = a.StartAt,
               EndAt = a.EndAt,
               IsSpecialAppointment = a.IsSpecialAppointment,
               Reason = a.Reason
           })
           .ToListAsync(ct);
        }

        public async Task<MonthlyAppointmentAssistanceCountDto> GetMonthlyAppointmentAssistanceCountAsync(int year, int month, CancellationToken ct)
        {
            var startMonth = new DateTime(year, month, 1);
            var endMonth = startMonth.AddMonths(1);

            var query = _context.Appointments
                .AsNoTracking()
                .Where(a => 
                a.StartAt >= startMonth && 
                a.StartAt < endMonth &&
                a.IsSpecialAppointment == false);

            return new MonthlyAppointmentAssistanceCountDto
            {
                AppointmentCount = await query.CountAsync(),
                AssistanceCount = await query.CountAsync(a => a.Asistence == true, ct)
            };
        }

        public async Task<Dictionary<int, List<(Guid AppointmentId, DateTime StartAt)>>> GetAppointmentsForAbsenceAlertAsync(CancellationToken ct)
        {
            var today = _dateTimeProvider.UtcNow.Date;

            var result = await _context.Appointments
                .AsNoTracking()
                .Where(a => a.StartAt <= _dateTimeProvider.UtcNow)
                .GroupBy(a => a.PatientId)
                .Select(g => new
                {
                    PatientId = g.Key,
                    LastTwoAppointments = g.OrderByDescending(a => a.StartAt).Take(2).ToList()
                })
                .ToListAsync(ct);

            return result
                .Where(x => x.LastTwoAppointments.Count == 2 &&
                            x.LastTwoAppointments.All(a => !a.Asistence && !a.Checked))
                .ToDictionary(
                    x => x.PatientId,
                    x => x.LastTwoAppointments
                        .Select(a => (AppointmentId: a.Id, a.StartAt)).ToList()
                );
        }
    }
}
