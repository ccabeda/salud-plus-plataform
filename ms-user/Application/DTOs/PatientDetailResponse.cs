namespace Application.DTOs;

public class PatientDetailResponse
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ClinicId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateTime BirthDate { get; set; }
    public string HealthInsurance { get; set; } = string.Empty;
    public int Points { get; set; }
    public string Level { get; set; } = string.Empty;
}
