namespace Application.UseCases.Disciplines.Commands;

public class UpdateDisciplineCommand
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
