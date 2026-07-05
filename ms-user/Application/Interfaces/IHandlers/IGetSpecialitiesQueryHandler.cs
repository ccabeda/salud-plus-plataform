using Application.DTOs;
using Application.UseCases.Specialities.Queries;

namespace Application.Interfaces.IHandlers;

public interface IGetSpecialitiesQueryHandler
{
    Task<PagedResultResponse<SpecialityResponse>> Handle(GetSpecialitiesQuery query);
}
