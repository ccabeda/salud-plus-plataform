namespace Application.UseCases._MedicalHistories.Commands
{
    public class CreateMedicalHistoryCommand
    {
        public int PatientId { get; set; }
        public int ProfessionalId { get; set; }
        public string Details { get; set; } = string.Empty;
        public int? ExerciseId { get; set; }
        public bool Complete { get; set; }
    }
}
