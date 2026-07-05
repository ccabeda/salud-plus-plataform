using Application.DTOs;
using Application.UseCases.Users.Commands;

namespace Application.Interfaces.IHandlers;

public interface ICreateAdminCommandHandler
{
    Task<UserCreatedByAdminResponse> Handle(CreateAdminCommand command);
}
