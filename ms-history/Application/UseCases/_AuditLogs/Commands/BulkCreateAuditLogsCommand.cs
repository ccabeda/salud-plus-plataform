using System.Collections.Generic;

namespace Application.UseCases._AuditLogs.Commands
{
    public class BulkCreateAuditLogsCommand
    {
        public List<CreateAuditLogCommand> Logs { get; set; } = new();
    }
}
