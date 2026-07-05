namespace Application.UseCases._MedicalHistories.Queries
{
    public class GetMedicalHistoryByPatientIdQuery
    {
        public int PatientId { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}