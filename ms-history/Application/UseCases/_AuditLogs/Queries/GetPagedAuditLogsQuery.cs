using System;

namespace Application.UseCases._AuditLogs.Queries
{
    public class GetPagedAuditLogsQuery
    {
        public string? Action { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? UserId { get; set; }
        public string? EntityType { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
