namespace Domain.Entities;

public class Exercise
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int Score { get; set; }
    public ExerciseContent? Content { get; set; }
    public ICollection<MedicalHistory> MedicalHistories { get; set; } = new List<MedicalHistory>();

    public void Update(string name, string description, string category, string type, int score)
    {
        Name = name;
        Description = description;
        Category = category;
        Type = type;
        Score = score;
    }

    public void SetConfiguration(string? configuration)
    {
        if (string.IsNullOrWhiteSpace(configuration))
        {
            Content = null;
            return;
        }

        if (Content == null)
        {
            Content = new ExerciseContent
            {
                ExerciseId = Id,
                Configuration = configuration
            };
            return;
        }

        Content.Configuration = configuration;
    }
}
