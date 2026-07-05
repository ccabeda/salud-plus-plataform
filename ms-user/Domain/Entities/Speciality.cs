namespace Domain.Entities;

public class Speciality
{
    public int Id { get; set; }
    public int DisciplineId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; } = 0;
    public Discipline Discipline { get; set; } = null!;
    public ICollection<Professional> Professionals { get; set; } = [];
}
