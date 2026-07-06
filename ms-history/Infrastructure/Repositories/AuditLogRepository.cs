using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly AppDbContext _context;

    public AuditLogRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(AuditLog auditlog)
    {
        await _context.AuditLogs.AddAsync(auditlog);
    }

    public async Task AddRangeAsync(IEnumerable<AuditLog> auditLogs)
    {
        await _context.AuditLogs.AddRangeAsync(auditLogs);
    }

    public async Task<AuditLog?> GetByIdAsync(Guid id)
    {
        return await _context.AuditLogs
            .AsNoTracking()
            .FirstOrDefaultAsync(log => log.Id == id);
    }

    public async Task<IEnumerable<AuditLog?>> GetByPatientIdAsync(int id)
    {
        return await _context.AuditLogs
            .AsNoTracking()
            .Where(log => log.UserId == id)
            .ToListAsync();
    }

    public async Task<IEnumerable<AuditLog>> GetAllAsync()
    {
        return await _context.AuditLogs
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<int> GetMonthlyPatientAffiliationsCountAsync(int clinicId, int year, int month)
    {
        return await _context.AuditLogs
            .AsNoTracking()
            .CountAsync(log =>
                log.UserId == clinicId &&
                log.Action == "UserCreation" &&
                log.EntityType == "Patient" &&
                log.CreatedAt.Year == year &&
                log.CreatedAt.Month == month);
    }

    public async Task<(IEnumerable<AuditLog> Items, int TotalCount)> GetFilteredAndPagedAsync(
        string? action,
        DateTime? createdAt,
        int? userId,
        string? entityType,
        int pageNumber,
        int pageSize)
    {
        var query = _context.AuditLogs.AsNoTracking();

        if (!string.IsNullOrEmpty(action))
        {
            query = query.Where(log => log.Action == action);
        }

        if (createdAt.HasValue)
        {
            query = query.Where(log => log.CreatedAt.Date == createdAt.Value.Date);
        }

        if (userId.HasValue)
        {
            query = query.Where(log => log.UserId == userId.Value);
        }

        if (!string.IsNullOrEmpty(entityType))
        {
            query = query.Where(log => log.EntityType == entityType);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(log => log.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }
}
