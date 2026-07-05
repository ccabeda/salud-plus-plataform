using Application.UseCases._AuditLogs.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IService
{
    public interface IMicroserviceHistory
    {
        public Task CreateOneAuditLogAsync(CreateAuditLogCommand command, string? tokenInMemory = null);
        public Task CreateAuditLogsByBulkAsync(List<CreateAuditLogCommand> bulk, string? tokenInMemory = null);
    }
}
