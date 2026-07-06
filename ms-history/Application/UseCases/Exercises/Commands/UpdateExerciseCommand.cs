namespace Application.UseCases.Exercises.Commands
{
    public class UpdateExerciseCommand
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string? Configuration { get; set; }
        public int Score { get; set; }
    }
}
