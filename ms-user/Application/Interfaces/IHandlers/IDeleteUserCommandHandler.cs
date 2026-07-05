using Application.UseCases.Users.Commands;

namespace Application.Interfaces.IHandlers;

public interface IDeleteUserCommandHandler
{
    Task Handle(DeleteUserCommand command);
}
