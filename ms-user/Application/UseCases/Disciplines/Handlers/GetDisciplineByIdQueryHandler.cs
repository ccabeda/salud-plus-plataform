using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Disciplines.Queries;

namespace Application.UseCases.Disciplines.Handlers;

public class GetDisciplineByIdQueryHandler : IGetDisciplineByIdQueryHandler
{
    private readonly IRepositoryDisciplineQuery _repositoryDisciplineQuery;

    public GetDisciplineByIdQueryHandler(IRepositoryDisciplineQuery repositoryDisciplineQuery)
    {
        _repositoryDisciplineQuery = repositoryDisciplineQuery;
    }

    public async Task<DisciplineResponse> Handle(GetDisciplineByIdQuery query)
    {
        var discipline = await _repositoryDisciplineQuery.GetById(query.Id);
        if (discipline is null)
        {
            throw new KeyNotFoundException("La disciplina indicada no existe.");
        }

        return new DisciplineResponse
        {
            Id = discipline.Id,
            Name = discipline.Name,
            Description = discipline.Description
        };
    }
}
