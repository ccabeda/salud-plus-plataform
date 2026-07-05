using Application.DTOs;
using Application.UseCases.Users.Commands;

namespace Application.Interfaces.IHandlers;

public interface ILoginCommandHandler
{
    Task<LoginResponse> HandleAsync(LoginCommand command);
}
