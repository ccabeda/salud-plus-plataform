using Application.UseCases._AuditLogs.Commands;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers._AuditLogs
{
    public interface IBulkCreateAuditLogsCommandHandler
    {
        Task<IEnumerable<Guid>> HandleAsync(BulkCreateAuditLogsCommand command);
    }
}