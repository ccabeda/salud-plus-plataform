using Application.UseCases._AuditLogs.Queries;
using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

using Application.DTOs;

namespace Application.Interfaces.Handlers._AuditLogs
{
    public interface IGetAuditLogByPatientIdQueryHandler
    {
        Task<PagedResultDto<AuditLog>> HandleAsync(GetAuditLogByPatientIdQuery query);
    }
}
