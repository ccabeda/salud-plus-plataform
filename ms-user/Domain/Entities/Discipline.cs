namespace Domain.Entities;

public class Discipline
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public ICollection<Speciality> Specialities { get; set; } = [];
}
