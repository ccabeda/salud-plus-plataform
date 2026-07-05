namespace Application.DTOs;

public class CreateSpecialityRequest
{
    public int DisciplineId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
