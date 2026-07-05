using Application.DTOs;
using Application.UseCases.Disciplines.Queries;

namespace Application.Interfaces.IHandlers;

public interface IGetDisciplineByIdQueryHandler
{
    Task<DisciplineResponse> Handle(GetDisciplineByIdQuery query);
}
