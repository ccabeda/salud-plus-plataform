using Application.DTOs;
using Application.UseCases.AuditLogs.Queries;
using Domain.Entities;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers.AuditLogs
{
    public interface IGetPagedAuditLogsQueryHandler
    {
        Task<PagedResultDto<AuditLog>> HandleAsync(GetPagedAuditLogsQuery query);
    }
}
