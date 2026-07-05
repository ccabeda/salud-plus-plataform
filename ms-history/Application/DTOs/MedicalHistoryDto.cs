namespace Application.DTOs
{
    public class MedicalHistoryDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int ProfessionalId { get; set; }
        public int? ExerciseId { get; set; }
        public string Details { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool Complete { get; set; }
        public byte[]? AudioData { get; set; }
    }
}
