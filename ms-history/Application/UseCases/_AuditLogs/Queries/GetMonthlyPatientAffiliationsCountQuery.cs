namespace Application.UseCases._AuditLogs.Queries
{
    public class GetMonthlyPatientAffiliationsCountQuery
    {
        public int ClinicId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
    }
}
