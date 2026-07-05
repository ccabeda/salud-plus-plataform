using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Professionals.Queries;

namespace Application.UseCases.Professionals.Handlers;

public class GetProfessionalIdsByDisciplineQueryHandler : IGetProfessionalIdsByDisciplineQueryHandler
{
    private readonly IRepositoryDisciplineQuery _repositoryDisciplineQuery;
    private readonly IRepositoryProfessionalQuery _repositoryProfessionalQuery;

    public GetProfessionalIdsByDisciplineQueryHandler(
        IRepositoryDisciplineQuery repositoryDisciplineQuery,
        IRepositoryProfessionalQuery repositoryProfessionalQuery)
    {
        _repositoryDisciplineQuery = repositoryDisciplineQuery;
        _repositoryProfessionalQuery = repositoryProfessionalQuery;
    }

    public async Task<ProfessionalIdsByDisciplineResponse> Handle(GetProfessionalIdsByDisciplineQuery query)
    {
        if (query.DisciplineId < 1)
        {
            throw new InvalidOperationException("La disciplina es obligatoria.");
        }

        var discipline = await _repositoryDisciplineQuery.GetById(query.DisciplineId);
        if (discipline is null)
        {
            throw new KeyNotFoundException("La disciplina indicada no existe.");
        }

        var professionals = await _repositoryProfessionalQuery.GetByDiscipline(query.DisciplineId, query.ClinicId);

        return new ProfessionalIdsByDisciplineResponse
        {
            Professionals = professionals
        };
    }
}
