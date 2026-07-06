using Application.DTOs;
using Application.Interfaces;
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
    private readonly IUnitOfWork _unitOfWork;

    public UpdateUserByAdminHandler(
        UserManager<User> userManager,
        IRepositoryProfessionalCommand repositoryProfessionalCommand,
        IRepositorySpecialityQuery repositorySpecialityQuery,
        IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _repositoryProfessionalCommand = repositoryProfessionalCommand;
        _repositorySpecialityQuery = repositorySpecialityQuery;
        _unitOfWork = unitOfWork;
    }

    public async Task<UserUpdatedByAdminResponse> Handle(UpdateUserByAdminCommand command)
    {
        var user = await _userManager.FindByIdAsync(command.Id.ToString());
        if (user is null)
        {
            throw new KeyNotFoundException("El usuario indicado no existe.");
        }

        var normalizedRole = ResolveRole(command.Role);
        await ValidateProfessionalDataIfNeeded(command, normalizedRole);

        await _unitOfWork.BeginTransactionAsync();
        IList<string> currentRoles;

        try
        {
            user.Email = command.Email;
            user.UserName = command.Email;
            user.Name = command.Name;
            user.Surname = command.Surname;
            user.PhoneNumber = command.PhoneNumber;
            user.ClinicId = command.ClinicId;

            var updateResult = await _userManager.UpdateAsync(user);
            EnsureSucceeded(updateResult);

            currentRoles = await _userManager.GetRolesAsync(user);
            if (!string.IsNullOrWhiteSpace(normalizedRole) && !currentRoles.Contains(normalizedRole))
            {
                if (currentRoles.Count > 0)
                {
                    var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
                    EnsureSucceeded(removeResult);
                }

                var addResult = await _userManager.AddToRoleAsync(user, normalizedRole);
                EnsureSucceeded(addResult);
            }

            if (string.Equals(normalizedRole, UserRoles.Professional, StringComparison.OrdinalIgnoreCase))
            {
                var professional = await _repositoryProfessionalCommand.GetByUserId(user.Id);
                if (professional is null)
                {
                    await _repositoryProfessionalCommand.Create(new Professional
                    {
                        UserId = user.Id,
                        SpecialityId = command.SpecialityId!.Value,
                        Licence = command.Licence!.Trim()
                    });
                }
                else
                {
                    professional.SpecialityId = command.SpecialityId!.Value;
                    professional.Licence = command.Licence!.Trim();
                }

                await _repositoryProfessionalCommand.Save();
            }

            await _unitOfWork.CommitTransactionAsync();
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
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

    private async Task ValidateProfessionalDataIfNeeded(UpdateUserByAdminCommand command, string? normalizedRole)
    {
        if (!string.Equals(normalizedRole, UserRoles.Professional, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (!command.SpecialityId.HasValue)
        {
            throw new InvalidOperationException("La especialidad es obligatoria para un profesional.");
        }

        if (string.IsNullOrWhiteSpace(command.Licence))
        {
            throw new InvalidOperationException("La matricula es obligatoria para un profesional.");
        }

        var specialityExists = await _repositorySpecialityQuery.Exists(command.SpecialityId.Value);
        if (!specialityExists)
        {
            throw new KeyNotFoundException("La especialidad indicada no existe.");
        }
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(error => error.Description)));
        }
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
