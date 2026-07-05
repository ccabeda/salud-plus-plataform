namespace Application.UseCases.Users.Commands;

public class UpdateUserByAdminCommand
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public int ClinicId { get; set; }
    public string Role { get; set; } = string.Empty;
    public int? SpecialityId { get; set; }
    public string? Licence { get; set; }
}
