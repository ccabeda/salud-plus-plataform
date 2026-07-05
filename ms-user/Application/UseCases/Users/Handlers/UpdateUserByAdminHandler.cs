using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Users.Commands;
using Domain.Constants;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Application.UseCases.Users.Handlers;

public class UpdateUserByAdminHandler : IUpdateUserByAdminHandler
{
    private readonly UserManager<User> _userManager;
    private readonly IRepositoryProfessionalCommand _repositoryProfessionalCommand;
    private readonly IRepositorySpecialityQuery _repositorySpecialityQuery;

    public UpdateUserByAdminHandler(
        UserManager<User> userManager,
        IRepositoryProfessionalCommand repositoryProfessionalCommand,
        IRepositorySpecialityQuery repositorySpecialityQuery)
    {
        _userManager = userManager;
        _repositoryProfessionalCommand = repositoryProfessionalCommand;
        _repositorySpecialityQuery = repositorySpecialityQuery;
    }

    public async Task<UserUpdatedByAdminResponse> Handle(UpdateUserByAdminCommand command)
    {
        var user = await _userManager.FindByIdAsync(command.Id.ToString());
        if (user is null)
        {
            throw new KeyNotFoundException("El usuario indicado no existe.");
        }

        user.Email = command.Email;
        user.UserName = command.Email;
        user.Name = command.Name;
        user.Surname = command.Surname;
        user.PhoneNumber = command.PhoneNumber;
        user.ClinicId = command.ClinicId;

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            throw new InvalidOperationException(string.Join(" ", updateResult.Errors.Select(error => error.Description)));
        }

        var normalizedRole = ResolveRole(command.Role);
        var currentRoles = await _userManager.GetRolesAsync(user);
        if (!string.IsNullOrWhiteSpace(normalizedRole) && !currentRoles.Contains(normalizedRole))
        {
            if (currentRoles.Count > 0)
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
                if (!removeResult.Succeeded)
                {
                    throw new InvalidOperationException(string.Join(" ", removeResult.Errors.Select(error => error.Description)));
                }
            }

            var addResult = await _userManager.AddToRoleAsync(user, normalizedRole);
            if (!addResult.Succeeded)
            {
                throw new InvalidOperationException(string.Join(" ", addResult.Errors.Select(error => error.Description)));
            }
        }

        if (string.Equals(normalizedRole, UserRoles.Professional, StringComparison.OrdinalIgnoreCase))
        {
            if (!command.SpecialityId.HasValue)
            {
                throw new InvalidOperationException("La especialidad es obligatoria para un profesional.");
            }

            var licence = command.Licence?.Trim();
            if (string.IsNullOrWhiteSpace(licence))
            {
                throw new InvalidOperationException("La matricula es obligatoria para un profesional.");
            }

            var specialityExists = await _repositorySpecialityQuery.Exists(command.SpecialityId.Value);
            if (!specialityExists)
            {
                throw new KeyNotFoundException("La especialidad indicada no existe.");
            }

            var professional = await _repositoryProfessionalCommand.GetByUserId(user.Id);
            if (professional is null)
            {
                await _repositoryProfessionalCommand.Create(new Professional
                {
                    UserId = user.Id,
                    SpecialityId = command.SpecialityId.Value,
                    Licence = licence
                });
            }
            else
            {
                professional.SpecialityId = command.SpecialityId.Value;
                professional.Licence = licence;
            }

            await _repositoryProfessionalCommand.Save();
        }

        return new UserUpdatedByAdminResponse
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            Name = user.Name,
            Surname = user.Surname,
            Role = normalizedRole ?? currentRoles.FirstOrDefault() ?? string.Empty
        };
    }

    private static string? ResolveRole(string role)
    {
        if (string.IsNullOrWhiteSpace(role))
        {
            return null;
        }

        if (string.Equals(role, UserRoles.Admin, StringComparison.OrdinalIgnoreCase))
        {
            return UserRoles.Admin;
        }

        if (string.Equals(role, UserRoles.Secretary, StringComparison.OrdinalIgnoreCase))
        {
            return UserRoles.Secretary;
        }

        if (string.Equals(role, UserRoles.Professional, StringComparison.OrdinalIgnoreCase))
        {
            return UserRoles.Professional;
        }

        if (string.Equals(role, UserRoles.Patient, StringComparison.OrdinalIgnoreCase))
        {
            return UserRoles.Patient;
        }

        throw new InvalidOperationException("Rol invalido.");
    }
}
