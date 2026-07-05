namespace Application.DTOs;

public class SpecialityResponse
{
    public int Id { get; set; }
    public int DisciplineId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; } = 0;
}
