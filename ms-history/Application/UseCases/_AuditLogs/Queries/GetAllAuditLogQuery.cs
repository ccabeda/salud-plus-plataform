namespace Application.UseCases._AuditLogs.Queries
{
    public class GetAllAuditLogQuery 
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}