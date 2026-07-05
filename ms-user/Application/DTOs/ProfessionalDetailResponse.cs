namespace Application.DTOs;

public class ProfessionalDetailResponse
{
    public int ProfessionalId { get; set; }
    public int UserId { get; set; }
    public int ClinicId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public int SpecialityId { get; set; }
    public string SpecialityName { get; set; } = string.Empty;
    public int DisciplineId { get; set; }
    public string DisciplineName { get; set; } = string.Empty;
    public string Licence { get; set; } = string.Empty;
}
