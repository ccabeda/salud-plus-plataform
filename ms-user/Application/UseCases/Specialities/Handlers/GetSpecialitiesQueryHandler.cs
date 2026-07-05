using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Specialities.Queries;

namespace Application.UseCases.Specialities.Handlers;

public class GetSpecialitiesQueryHandler : IGetSpecialitiesQueryHandler
{
    private readonly IRepositorySpecialityQuery _repositorySpecialityQuery;

    public GetSpecialitiesQueryHandler(IRepositorySpecialityQuery repositorySpecialityQuery)
    {
        _repositorySpecialityQuery = repositorySpecialityQuery;
    }

    public async Task<PagedResultResponse<SpecialityResponse>> Handle(GetSpecialitiesQuery query)
    {
        ValidateFilters(query);
        ValidatePagination(query);

        return await _repositorySpecialityQuery.GetSpecialities(query.Name, query.Description, query.DisciplineId, query.Page, query.PageSize);
    }

    private static void ValidateFilters(GetSpecialitiesQuery query)
    {
        if (query.DisciplineId.HasValue && query.DisciplineId.Value < 1)
        {
            throw new InvalidOperationException("La disciplina debe ser mayor o igual a 1.");
        }
    }

    private static void ValidatePagination(GetSpecialitiesQuery query)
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
