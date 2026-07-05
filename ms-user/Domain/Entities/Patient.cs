namespace Domain.Entities;

public class Patient
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTime BirthDate { get; set; }
    public string HealthInsurance { get; set; } = string.Empty;
    public int Points { get; set; }
    public string Level { get; set; } = string.Empty;

    public User User { get; set; } = null!;
}
