namespace Application.UseCases._MedicalHistories.Queries
{
    public class GetCompletedExercisesByPatientIdQuery
    {
        public int PatientId { get; set; }

        public int? ProfessionalId { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}