using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence;

using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class MedicalHistoryRepository : IMedicalHistoryRepository
    {
        private readonly AppDbContext _context;

        public MedicalHistoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(MedicalHistory history)
        {
            await _context.MedicalHistories.AddAsync(history);
        }

        public async Task<MedicalHistory?> GetByIdAsync(int id)
        {
            return await _context.MedicalHistories.FindAsync(id);
        }

        public async Task<IEnumerable<MedicalHistory>> GetByPatientIdAsync(int patientId)
        {
            return await _context.MedicalHistories.Where(h => h.PatientId == patientId).ToListAsync();
        }

        public async Task<(IEnumerable<MedicalHistory> Items, int TotalCount)> GetPagedByPatientIdAsync(int patientId, int pageNumber, int pageSize)
        {
            var query = _context.MedicalHistories.Where(h => h.PatientId == patientId);
            
            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
                
            return (items, totalCount);
        }

        public async Task<int> GetAbandonmentCountByMonthAsync(int year, int month)
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1);

            return await _context.MedicalHistories
                .AsNoTracking()
                .Where(h =>
                    h.Failed &&
                    h.EndAt >= startDate &&
                    h.EndAt < endDate)
                .Select(h => h.PatientId)
                .Distinct()
                .CountAsync();
        }

        public async Task<(IEnumerable<MedicalHistory> Items, int TotalCount)> GetCompletedExercisesByPatientIdAsync(
                        int patientId,
                        int? professionalId,
                        int pageNumber,
                        int pageSize)
        {
            var query = _context.MedicalHistories
                .Include(h => h.Exercise)
                .Where(h =>
                    h.PatientId == patientId &&
                    h.Complete &&
                    h.ExerciseId != null);

            if (professionalId.HasValue)
                query = query.Where(h => h.ProfessionalId == professionalId.Value);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(h => h.EndAt)
                .ThenByDescending(h => h.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<IEnumerable<MedicalHistory>> GetAllAsync()
        {
            return await _context.MedicalHistories.ToListAsync();
        }

        public async Task<(IEnumerable<MedicalHistory> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize)
        {
            var totalCount = await _context.MedicalHistories.CountAsync();
            var items = await _context.MedicalHistories
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
                
            return (items, totalCount);
        }

        public async Task UpdateAsync(MedicalHistory history)
        {
            _context.MedicalHistories.Update(history);
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(MedicalHistory history)
        {
            _context.MedicalHistories.Remove(history);
            await Task.CompletedTask;
        }


    }
}