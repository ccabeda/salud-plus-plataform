using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories
{
    public interface IAuditLogRepository
    {
        Task AddAsync(AuditLog auditlog);
        Task AddRangeAsync(IEnumerable<AuditLog> auditLogs);
        Task<AuditLog?> GetByIdAsync(Guid id);
        Task<IEnumerable<AuditLog?>> GetByPatientIdAsync(int id);
        Task<int> GetMonthlyPatientAffiliationsCountAsync(int clinicId, int year, int month);
        Task<IEnumerable<AuditLog>> GetAllAsync();
        Task<(IEnumerable<AuditLog> Items, int TotalCount)> GetFilteredAndPagedAsync(string? action, DateTime? createdAt, int? userId, string? entityType, int pageNumber, int pageSize);
    }
}