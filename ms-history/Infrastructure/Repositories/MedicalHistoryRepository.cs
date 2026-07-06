using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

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
        return await _context.MedicalHistories
            .AsNoTracking()
            .Where(history => history.PatientId == patientId)
            .ToListAsync();
    }

    public async Task<(IEnumerable<MedicalHistory> Items, int TotalCount)> GetPagedByPatientIdAsync(
        int patientId,
        int pageNumber,
        int pageSize)
    {
        var query = _context.MedicalHistories
            .AsNoTracking()
            .Where(history => history.PatientId == patientId);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<MedicalHistory?> GetPendingExerciseByPatientIdAsync(int patientId)
    {
        return await _context.MedicalHistories
            .Include(history => history.Exercise)
            .ThenInclude(exercise => exercise!.Content)
            .Where(history =>
                history.PatientId == patientId &&
                !history.Complete &&
                !history.Failed &&
                history.ExerciseId != null)
            .OrderBy(history => history.EndAt)
            .ThenBy(history => history.CreatedAt)
            .FirstOrDefaultAsync();
    }

    public async Task<MedicalHistory?> GetPendingExerciseByPatientAndProfessionalAsync(int patientId, int professionalId)
    {
        return await _context.MedicalHistories
            .Where(history =>
                history.PatientId == patientId &&
                history.ProfessionalId == professionalId &&
                !history.Complete &&
                !history.Failed)
            .OrderBy(history => history.EndAt)
            .ThenBy(history => history.CreatedAt)
            .FirstOrDefaultAsync();
    }

    public async Task<int> GetAbandonmentCountByMonthAsync(int year, int month)
    {
        var startDate = new DateTime(year, month, 1);
        var endDate = startDate.AddMonths(1);

        return await _context.MedicalHistories
            .AsNoTracking()
            .Where(history =>
                history.Failed &&
                history.EndAt >= startDate &&
                history.EndAt < endDate)
            .Select(history => history.PatientId)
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
            .AsNoTracking()
            .Include(history => history.Exercise)
            .Where(history =>
                history.PatientId == patientId &&
                history.Complete &&
                history.ExerciseId != null);

        if (professionalId.HasValue)
        {
            query = query.Where(history => history.ProfessionalId == professionalId.Value);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(history => history.EndAt)
            .ThenByDescending(history => history.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<IEnumerable<MedicalHistory>> GetAllAsync()
    {
        return await _context.MedicalHistories
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<(IEnumerable<MedicalHistory> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize)
    {
        var query = _context.MedicalHistories.AsNoTracking();
        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public Task UpdateAsync(MedicalHistory history)
    {
        _context.MedicalHistories.Update(history);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(MedicalHistory history)
    {
        _context.MedicalHistories.Remove(history);
        return Task.CompletedTask;
    }
}
