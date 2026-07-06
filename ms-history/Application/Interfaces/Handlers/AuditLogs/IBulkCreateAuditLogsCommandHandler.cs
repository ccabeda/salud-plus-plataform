using Application.UseCases.AuditLogs.Commands;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers.AuditLogs
{
    public interface IBulkCreateAuditLogsCommandHandler
    {
        Task<IEnumerable<Guid>> HandleAsync(BulkCreateAuditLogsCommand command);
    }
}