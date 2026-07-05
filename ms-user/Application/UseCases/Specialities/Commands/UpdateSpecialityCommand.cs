namespace Application.UseCases.Specialities.Commands;

public class UpdateSpecialityCommand
{
    public int Id { get; set; }
    public int DisciplineId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
