namespace Domain.Entities
{
    public class ExerciseContent
    {
        public int Id { get; set; }
        public int ExerciseId { get; set; }
        public string Configuration { get; set; } = string.Empty;
        public Exercise Exercise { get; set; }
    }
}
