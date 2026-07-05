using Application.DTOs;
using Application.UseCases.Users.Commands;

namespace Application.Interfaces.IHandlers;

public interface ICreateSecretaryCommandHandler
{
    Task<UserCreatedByAdminResponse> Handle(CreateSecretaryCommand command);
}
