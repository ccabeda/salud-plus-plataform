using Application.UseCases.AuditLogs.Queries;
using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

using Application.DTOs;

namespace Application.Interfaces.Handlers.AuditLogs
{
    public interface IGetAllAuditLogQueryHandler
    {
        Task<PagedResultDto<AuditLog>> HandleAsync(GetAllAuditLogQuery query);
    }
}
