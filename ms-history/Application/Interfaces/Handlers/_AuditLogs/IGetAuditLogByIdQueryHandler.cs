using Application.UseCases._AuditLogs.Queries;
using Domain.Entities;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers._AuditLogs
{
    public interface IGetAuditLogByIdQueryHandler
    {
        Task<AuditLog?> HandleAsync(GetAuditLogByIdQuery query);
    }
}
