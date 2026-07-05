using Application.DTOs;
using Application.UseCases.Users.Commands;

namespace Application.Interfaces.IHandlers;

public interface IUpdateCurrentUserHandler
{
    Task<UserDetailResponse> Handle(UpdateCurrentUserCommand command);
}
