using Application.UseCases.AuditLogs.Commands;
using System;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers.AuditLogs
{
    public interface ICreateAuditLogCommandHandler
    {
        Task<Guid> HandleAsync(CreateAuditLogCommand command);
    }
}
