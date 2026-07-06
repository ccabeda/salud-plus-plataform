using Application.DTOs;
using Application.Interfaces.IRepository.IQuery;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.Queries
{
    public class RepositoryAgendaQuery : IRepositoryAgendaQuery
    {
        private readonly AppDbContext _context;

        public RepositoryAgendaQuery(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<AgendaDto>> GetAgendaTotalAsync(CancellationToken ct)
        {
            return await _context.Agendas
                .AsNoTracking()
                .OrderBy(a => a.ProfessionalId)
                .ThenBy(a => a.WeekDay)
                .ThenBy(a => a.StartHour)
                .Select(a => new AgendaDto
                {
                    Id = a.Id,
                    ProfessionalId = a.ProfessionalId,
                    WeekDay = a.WeekDay.ToString(),
                    StartHour = a.StartHour,
                    EndHour = a.EndHour
                })
                .ToListAsync(ct);
        }

        public async Task<List<AgendaDto>> GetByProfessionalIdAsync(int professionalId, CancellationToken ct)
        {
            return await _context.Agendas
                .AsNoTracking()
                .Where(a => a.ProfessionalId == professionalId)
                .OrderBy(a => a.WeekDay)
                .ThenBy(a => a.StartHour)
                .Select(a => new AgendaDto
                {
                    Id = a.Id,
                    ProfessionalId = a.ProfessionalId,
                    WeekDay = a.WeekDay.ToString(),
                    StartHour = a.StartHour,
                    EndHour = a.EndHour
                })
                .ToListAsync(ct);
        }

        public async Task<bool> ProfessionalWorksAtAsync(int professionalId, DateTime startAt, DateTime endAt, CancellationToken ct)
        {
            var localStartAt = ToClinicLocalTime(startAt);
            var localEndAt = ToClinicLocalTime(endAt);
            var weekDay = localStartAt.DayOfWeek.ToString();
            
            if (!Enum.TryParse<WeekDays>(weekDay, out var weekDayEnum))
            {
                return false; 
            }

            var startHour = TimeOnly.FromDateTime(localStartAt);
            var endHour = TimeOnly.FromDateTime(localEndAt);

            return await _context.Agendas
                .AsNoTracking()
                .AnyAsync(a =>
                    a.ProfessionalId == professionalId &&
                    a.WeekDay == weekDayEnum &&
                    a.StartHour <= startHour &&
                    a.EndHour >= endHour,
                    ct);
        }

        public async Task<bool> ExistsOverlappingAgendaAsync(int professionalId, WeekDays weekDay, TimeOnly startHour, TimeOnly endHour, CancellationToken ct)
        {
            return await _context.Agendas
                .AsNoTracking()
                .AnyAsync(a =>
                    a.ProfessionalId == professionalId &&
                    a.WeekDay == weekDay &&
                    a.StartHour < endHour &&
                    startHour < a.EndHour,
                    ct);
        }

        private static DateTime ToClinicLocalTime(DateTime dateTime)
        {
            var utcDateTime = dateTime.Kind == DateTimeKind.Utc
                ? dateTime
                : DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);

            try
            {
                var argentinaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Argentina Standard Time");
                return TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, argentinaTimeZone);
            }
            catch (TimeZoneNotFoundException)
            {
                var argentinaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Argentina/Buenos_Aires");
                return TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, argentinaTimeZone);
            }
        }
    }
}
