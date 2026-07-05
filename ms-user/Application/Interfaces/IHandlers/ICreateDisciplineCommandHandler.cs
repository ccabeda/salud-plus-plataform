using Application.DTOs;
using Application.UseCases.Disciplines.Commands;

namespace Application.Interfaces.IHandlers;

public interface ICreateDisciplineCommandHandler
{
    Task<DisciplineResponse> Handle(CreateDisciplineCommand command);
}
