using Application.DTOs;
using Application.UseCases.Disciplines.Queries;

namespace Application.Interfaces.IHandlers;

public interface IGetDisciplinesQueryHandler
{
    Task<PagedResultResponse<DisciplineResponse>> Handle(GetDisciplinesQuery query);
}
