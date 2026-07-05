using Application.DTOs;
using Application.Interfaces;
using Application.Interfaces.IHandlers;
using Application.UseCases.Users.Commands;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Application.UseCases.Users.Handlers;

public class LoginCommandHandler : ILoginCommandHandler
{
    private readonly UserManager<User> _userManager;
    private readonly IJwtProvider _jwtProvider;

    public LoginCommandHandler(UserManager<User> userManager, IJwtProvider jwtProvider)
    {
        _userManager = userManager;
        _jwtProvider = jwtProvider;
    }

    public async Task<LoginResponse> HandleAsync(LoginCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Email) || string.IsNullOrWhiteSpace(command.Password))
        {
            throw new InvalidOperationException("El email y la contraseña son obligatorios.");
        }

        var user = await _userManager.FindByEmailAsync(command.Email);
        if (user is null)
        {
            throw new InvalidOperationException("Credenciales incorrectas.");
        }

        var isPasswordValid = await _userManager.CheckPasswordAsync(user, command.Password);
        if (!isPasswordValid)
        {
            throw new InvalidOperationException("Credenciales incorrectas.");
        }

        var roles = await _userManager.GetRolesAsync(user);
        var token = _jwtProvider.GenerateToken(user, roles);

        return new LoginResponse
        {
            Token = token,
            Email = user.Email ?? string.Empty,
            Name = user.Name,
            Surname = user.Surname,
            PhoneNumber = user.PhoneNumber ?? string.Empty,
            ClinicId = user.ClinicId
        };
    }
}
