namespace Application.UseCases._MedicalHistories.Queries
{
    public class GetAllMedicalHistoryQuery 
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}