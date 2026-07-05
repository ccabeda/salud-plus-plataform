using Application.UseCases.Disciplines.Commands;

namespace Application.Interfaces.IHandlers;

public interface IDeleteDisciplineCommandHandler
{
    Task Handle(DeleteDisciplineCommand command);
}
