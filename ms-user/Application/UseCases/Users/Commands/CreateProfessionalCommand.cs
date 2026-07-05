using Application.DTOs;

namespace Application.UseCases.Users.Commands;

public class CreateProfessionalCommand : CreateUserCommandData
{
    public int SpecialityId { get; set; }
    public string Licence { get; set; } = string.Empty;
    public List<CreateProfessionalAgendaRequest> Agendas { get; set; } = [];
}
