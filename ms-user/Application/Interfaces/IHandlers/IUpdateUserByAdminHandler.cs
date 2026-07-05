using Application.DTOs;
using Application.UseCases.Users.Commands;

namespace Application.Interfaces.IHandlers;

public interface IUpdateUserByAdminHandler
{
    Task<UserUpdatedByAdminResponse> Handle(UpdateUserByAdminCommand command);
}
