namespace Domain.Entities;

public class Professional
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int SpecialityId { get; set; }
    public string Licence { get; set; } = string.Empty;

    public User User { get; set; } = null!;
    public Speciality Speciality { get; set; } = null!;
}
