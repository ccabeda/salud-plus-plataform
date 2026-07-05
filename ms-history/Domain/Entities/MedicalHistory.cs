namespace Domain.Entities
{
    public class MedicalHistory
    {
        public int Id { get; set; }

        public int PatientId { get; set; }

        public int ProfessionalId { get; set; }

        public int? ExerciseId { get; set; }

        public Exercise? Exercise { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime EndAt { get; set; }

        public string Details { get; set; } = string.Empty;

        public bool Complete { get; set; }

        public bool Failed { get; set; }

        public byte[]? AudioData { get; set; }
    }
}
