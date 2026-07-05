using Application.DTOs;

namespace Application.Interfaces.Services;

public interface IProfessionalAgendaService
{
    Task CreateProfessionalAgenda(int professionalId, List<CreateProfessionalAgendaRequest>? agendas);
}
