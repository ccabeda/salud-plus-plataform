using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Disciplines.Queries;

namespace Application.UseCases.Disciplines.Handlers;

public class GetDisciplinesQueryHandler : IGetDisciplinesQueryHandler
{
    private readonly IRepositoryDisciplineQuery _repositoryDisciplineQuery;

    public GetDisciplinesQueryHandler(IRepositoryDisciplineQuery repositoryDisciplineQuery)
    {
        _repositoryDisciplineQuery = repositoryDisciplineQuery;
    }

    public async Task<PagedResultResponse<DisciplineResponse>> Handle(GetDisciplinesQuery query)
    {
        ValidatePagination(query);

        return await _repositoryDisciplineQuery.GetDisciplines(query.Name, query.Description, query.Page, query.PageSize);
    }

    private static void ValidatePagination(GetDisciplinesQuery query)
    {
        if (query.Page < 1)
        {
            throw new InvalidOperationException("La pagina debe ser mayor o igual a 1.");
        }

        if (query.PageSize < 1)
        {
            throw new InvalidOperationException("El pageSize debe ser mayor o igual a 1.");
        }
    }
}
