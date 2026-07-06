using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.UseCases.Patients.Commands;
using Domain.Constants;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Application.UseCases.Patients.Handlers;

public class CreatePatientCommandHandler : ICreatePatientCommandHandler
{
    private readonly IRegisterPatientCommandHandler _registerPatientCommandHandler;
    private readonly UserManager<User> _userManager;

    public CreatePatientCommandHandler(
        IRegisterPatientCommandHandler registerPatientCommandHandler,
        UserManager<User> userManager)
    {
        _registerPatientCommandHandler = registerPatientCommandHandler;
        _userManager = userManager;
    }

    public async Task<UserCreatedByAdminResponse> Handle(CreatePatientCommand command)
    {
        var tempPassword = command.Password;

        var registerCmd = new RegisterPatientCommand
        {
            Email = command.Email,
            Password = tempPassword,
            Name = command.Name,
            Surname = command.Surname,
            ClinicId = command.ClinicId,
            BirthDate = command.BirthDate,
            HealthInsurance = command.HealthInsurance
        };

        await _registerPatientCommandHandler.HandleAsync(registerCmd);

        var user = await _userManager.FindByEmailAsync(command.Email);
        if (user == null)
        {
            throw new InvalidOperationException("Usuario recién creado no encontrado.");
        }

        return new UserCreatedByAdminResponse
        {
            Id      = user.Id,
            Email   = user.Email ?? string.Empty,
            Name    = user.Name,
            Surname = user.Surname,
            Role    = UserRoles.Patient
        };
    }
}
