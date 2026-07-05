using Application.DTOs;
using Application.Interfaces.IServices;
using Application.UseCases.Users.Commands;
using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;

namespace Application.Services;

public class UserCreationService
{
    private readonly UserManager<User> _userManager;
    private readonly IAuditLogService _auditlogService;
    public UserCreationService(UserManager<User> userManager, IAuditLogService auditlogService)
    {
        _userManager = userManager;
        _auditlogService = auditlogService;
    }

    public async Task<User> CreateUser(CreateUserCommandData command, string role)
    {
        ValidateUserData(command);

        var existingUser = await _userManager.FindByEmailAsync(command.Email);
        if (existingUser is not null)
        {
            throw new InvalidOperationException("Ya existe un usuario con ese email.");
        }

        var user = new User
        {
            Email = command.Email,
            UserName = command.Email,
            Name = command.Name,
            Surname = command.Surname,
            PhoneNumber = command.PhoneNumber,
            ClinicId = command.ClinicId
        };

        var createResult = await _userManager.CreateAsync(user, command.Password);
        EnsureSucceeded(createResult);

        var roleResult = await _userManager.AddToRoleAsync(user, role);
        EnsureSucceeded(roleResult);

        var audit = new CreateAuditLogRequest
        {
            UserId = user.ClinicId,
            Action = AuditAction.UserCreation.ToString(),
            EntityType = role,
            EntityId = user.Id.ToString(),
            Details = $"{{\"clinicId\":{user.ClinicId},\"concurrencyStamp\":\"{user.ConcurrencyStamp}\"}}"
        };
        await _auditlogService.createAuditLog(audit);

        return  user;
    }

    public static UserCreatedByAdminResponse MapUserCreatedResponse(User user, string role)
    {

        return new UserCreatedByAdminResponse
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            Name = user.Name,
            Surname = user.Surname,
            Role = role
        };
    }

    private static void ValidateUserData(CreateUserCommandData command)
    {
        if (string.IsNullOrWhiteSpace(command.Email))
        {
            throw new InvalidOperationException("El email es obligatorio.");
        }

        if (!new EmailAddressAttribute().IsValid(command.Email))
        {
            throw new InvalidOperationException("El email no tiene un formato valido.");
        }

        if (string.IsNullOrWhiteSpace(command.Name))
        {
            throw new InvalidOperationException("El nombre es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(command.Surname))
        {
            throw new InvalidOperationException("El apellido es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(command.Password) || command.Password.Length < 4)
        {
            throw new InvalidOperationException("La contraseña debe tener al menos 4 caracteres.");
        }
    }


    public async Task<User> ChangeUserPassword(string mail, string currentPassword, string newPassword)
    
    {
        var user = await _userManager.FindByEmailAsync(mail);
        
        if (user == null)
        {
            throw new InvalidOperationException("Usuario no encontrado.");
        }


        // Change the password
        var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
        EnsureSucceeded(result);

        var user2 = await _userManager.FindByEmailAsync(mail);

        return user2;

    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(error => error.Description)));
        }
    }
}
