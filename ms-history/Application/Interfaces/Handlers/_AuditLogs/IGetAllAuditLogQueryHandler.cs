using Application.UseCases._AuditLogs.Queries;
using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

using Application.DTOs;

namespace Application.Interfaces.Handlers._AuditLogs
{
    public interface IGetAllAuditLogQueryHandler
    {
        Task<PagedResultDto<AuditLog>> HandleAsync(GetAllAuditLogQuery query);
    }
}
