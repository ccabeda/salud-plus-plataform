using Application.UseCases._AuditLogs.Commands;
using System;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers._AuditLogs
{
    public interface ICreateAuditLogCommandHandler
    {
        Task<Guid> HandleAsync(CreateAuditLogCommand command);
    }
}
