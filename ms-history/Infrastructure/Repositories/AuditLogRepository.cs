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
            return await _context.AuditLogs.FindAsync(id);
        }

        public async Task<IEnumerable<AuditLog?>> GetByPatientIdAsync(int id)
        {
            return await _context.AuditLogs
                .Where(x => x.UserId == id)
                .ToListAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetAllAsync()
        {
            return await _context.AuditLogs.ToListAsync();
        }

        public async Task<int> GetMonthlyPatientAffiliationsCountAsync(int clinicId, int year, int month)
        {
            return await _context.AuditLogs
                .CountAsync(a => a.UserId == clinicId &&
                                 a.Action == "UserCreation" &&
                                 a.EntityType == "Patient" &&
                                 a.CreatedAt.Year == year &&
                                 a.CreatedAt.Month == month);
        }

        public async Task<(IEnumerable<AuditLog> Items, int TotalCount)> GetFilteredAndPagedAsync(string? action, DateTime? createdAt, int? userId, string? entityType, int pageNumber, int pageSize)
        {
            var query = _context.AuditLogs.AsQueryable();

            if (!string.IsNullOrEmpty(action))
            {
                query = query.Where(a => a.Action == action);
            }

            if (createdAt.HasValue)
            {
                query = query.Where(a => a.CreatedAt.Date == createdAt.Value.Date);
            }

            if (userId.HasValue)
            {
                query = query.Where(a => a.UserId == userId.Value);
            }

            if (!string.IsNullOrEmpty(entityType))
            {
                query = query.Where(a => a.EntityType == entityType);
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(a => a.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}