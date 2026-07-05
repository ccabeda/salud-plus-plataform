namespace Application.DTOs
{
    public class ExerciseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string Type { get; set; } = string.Empty;
        public int Score { get; set; }
        public string? Configuration { get; set; }
    }
}
