using Application.Interfaces.IHandlers;
using Application.Services;
using Application.UseCases.Users.Commands;
using Domain.Entities;


namespace Application.UseCases.Users.Handlers;

public class UpdatePasswordCommandHandler : IUpdatePasswordCommandHandler
{
    private readonly UserCreationService _userCreationService;
    public UpdatePasswordCommandHandler(UserCreationService userCreationService)
    {
        _userCreationService = userCreationService;
    }

    public async Task<User> Handle(UpdatePasswordCommand command)
    {
        var user = await _userCreationService.ChangeUserPassword(command.Mail, command.CurrentPassword, command.NewPassword);

        return user;
    }


}
