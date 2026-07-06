namespace Application.UseCases.AuditLogs.Queries
{
    public class GetAuditLogByPatientIdQuery
    {
        public int PatientId { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}