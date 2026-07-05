namespace Application.DTOs
{
    public class CompletedExerciseDto
    {
        public int MedicalHistoryId { get; set; }

        public int PatientId { get; set; }

        public int ExerciseId { get; set; }

        public string ExerciseName { get; set; } = string.Empty;

        public string ExerciseCategory { get; set; } = string.Empty;

        public int ExerciseScore { get; set; }

        public string Details { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime CompletedAt { get; set; }

        public bool HasAudio { get; set; }
    }
}