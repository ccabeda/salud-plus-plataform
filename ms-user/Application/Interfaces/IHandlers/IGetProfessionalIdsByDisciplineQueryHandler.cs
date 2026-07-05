using Application.DTOs;
using Application.UseCases.Professionals.Queries;

namespace Application.Interfaces.IHandlers;

public interface IGetProfessionalIdsByDisciplineQueryHandler
{
    Task<ProfessionalIdsByDisciplineResponse> Handle(GetProfessionalIdsByDisciplineQuery query);
}
