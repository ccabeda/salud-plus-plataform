namespace Application.DTOs;

public class CreateProfessionalRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public int ClinicId { get; set; }
    public int SpecialityId { get; set; }
    public string Licence { get; set; } = string.Empty;
    public List<CreateProfessionalAgendaRequest> Agendas { get; set; } = [];
}
