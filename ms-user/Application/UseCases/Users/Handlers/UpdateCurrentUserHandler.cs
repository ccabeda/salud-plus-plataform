using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.UseCases.Users.Commands;
using Application.UseCases.Users.Queries;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Application.UseCases.Users.Handlers;

public class UpdateCurrentUserHandler : IUpdateCurrentUserHandler
{
    private readonly UserManager<User> _userManager;
    private readonly IGetUserByIdQueryHandler _getUserByIdQueryHandler;

    public UpdateCurrentUserHandler(
        UserManager<User> userManager,
        IGetUserByIdQueryHandler getUserByIdQueryHandler)
    {
        _userManager = userManager;
        _getUserByIdQueryHandler = getUserByIdQueryHandler;
    }

    public async Task<UserDetailResponse> Handle(UpdateCurrentUserCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Name) || string.IsNullOrWhiteSpace(command.Surname))
        {
            throw new InvalidOperationException("Nombre y apellido son obligatorios.");
        }

        var user = await _userManager.FindByIdAsync(command.Id.ToString());
        if (user is null)
        {
            throw new KeyNotFoundException("El usuario indicado no existe.");
        }

        user.Name = command.Name.Trim();
        user.Surname = command.Surname.Trim();
        user.PhoneNumber = string.IsNullOrWhiteSpace(command.PhoneNumber)
            ? null
            : command.PhoneNumber.Trim();

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            throw new InvalidOperationException(string.Join(" ", updateResult.Errors.Select(error => error.Description)));
        }

        return await _getUserByIdQueryHandler.Handle(new GetUserByIdQuery { Id = user.Id });
    }
}
