using Application.DTOs;
using Application.UseCases.Users.Commands;
using Domain.Entities;

namespace Application.Interfaces.IHandlers;

public interface IUpdatePasswordCommandHandler
{
    Task<User> Handle(UpdatePasswordCommand command);
}
