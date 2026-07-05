namespace Application.DTOs;

public class UserListItemResponse
{
    public int Id { get; set; }
    public int? PatientId { get; set; }
    public int ClinicId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string Role { get; set; } = string.Empty;
    public int? SpecialityId { get; set; }
    public string? Licence { get; set; }
}
