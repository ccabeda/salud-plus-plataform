namespace Application.DTOs;

public class UpdateSpecialityRequest
{
    public int DisciplineId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
