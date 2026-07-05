namespace Application.UseCases._MedicalHistories.Commands
{
    public class UpdateMedicalHistoryCommand
    {
        public int Id { get; set; }

        public int PatientId { get; set; }

        public int ProfessionalId { get; set; }

        public string Details { get; set; } = string.Empty;

        public int? ExerciseId { get; set; }

        public bool Complete { get; set; }

        public bool Failed { get; set; }

        public DateTime EndAt { get; set; }

        public byte[]? AudioData { get; set; }
    }
}
