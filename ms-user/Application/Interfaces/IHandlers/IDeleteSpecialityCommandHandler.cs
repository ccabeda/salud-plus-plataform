using Application.UseCases.Specialities.Commands;

namespace Application.Interfaces.IHandlers;

public interface IDeleteSpecialityCommandHandler
{
    Task Handle(DeleteSpecialityCommand command);
}
