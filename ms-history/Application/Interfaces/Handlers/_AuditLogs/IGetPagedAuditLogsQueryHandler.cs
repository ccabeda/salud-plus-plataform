using Application.DTOs;
using Application.UseCases._AuditLogs.Queries;
using Domain.Entities;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers._AuditLogs
{
    public interface IGetPagedAuditLogsQueryHandler
    {
        Task<PagedResultDto<AuditLog>> HandleAsync(GetPagedAuditLogsQuery query);
    }
}
