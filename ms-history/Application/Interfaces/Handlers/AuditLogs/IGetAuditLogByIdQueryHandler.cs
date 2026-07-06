using Application.UseCases.AuditLogs.Queries;
using Domain.Entities;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers.AuditLogs
{
    public interface IGetAuditLogByIdQueryHandler
    {
        Task<AuditLog> HandleAsync(GetAuditLogByIdQuery query);
    }
}
