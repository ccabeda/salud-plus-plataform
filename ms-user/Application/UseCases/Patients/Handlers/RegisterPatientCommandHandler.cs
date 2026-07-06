using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IServices;
using Application.Services;
using Application.UseCases.Patients.Commands;
using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Application.UseCases.Patients.Handlers;

public class RegisterPatientCommandHandler : IRegisterPatientCommandHandler
{
    private readonly UserManager<User> _userManager;
    private readonly IRepositoryPatientCommand _repositoryPatientCommand;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditLogService _auditlogService;

    public RegisterPatientCommandHandler(
        UserManager<User> userManager,
        IRepositoryPatientCommand repositoryPatientCommand,
        IUnitOfWork unitOfWork,
        IAuditLogService auditlogService)
    {
        _userManager = userManager;
        _repositoryPatientCommand = repositoryPatientCommand;
        _unitOfWork = unitOfWork;
        _auditlogService = auditlogService;
    }

    public async Task HandleAsync(RegisterPatientCommand command)
    {
        ValidateCommand(command);

        var existingUser = await _userManager.FindByEmailAsync(command.Email);
        if (existingUser is not null)
        {
            throw new InvalidOperationException("Ya existe un usuario con ese email.");
        }

        await _unitOfWork.BeginTransactionAsync();

        try
        {
            var user = new User
            {
                Email = command.Email,
                UserName = command.Email,
                Name = command.Name,
                Surname = command.Surname,
                ClinicId = command.ClinicId
            };

            var createResult = await _userManager.CreateAsync(user, command.Password);
            EnsureSucceeded(createResult);

            var roleResult = await _userManager.AddToRoleAsync(user, UserRoles.Patient);
            EnsureSucceeded(roleResult);

            var patient = new Patient
            {
                UserId = user.Id,
                BirthDate = command.BirthDate,
                HealthInsurance = command.HealthInsurance,
                Points = 0,
                Level = PatientLevelService.ResolveLevelName(0)
            };

            await _repositoryPatientCommand.AddPatientAsync(patient);
            await _repositoryPatientCommand.SavePatientAsync();
            await _unitOfWork.CommitTransactionAsync();

            var audit = new CreateAuditLogRequest
            {
                UserId = command.ClinicId,
                Action = AuditAction.UserCreation.ToString(),
                EntityType = UserRoles.Patient,
                EntityId = user.Id.ToString(),
                Details = $"{{\"clinicId\":{user.ClinicId},\"concurrencyStamp\":\"{user.ConcurrencyStamp}\"}}"
            };
            await _auditlogService.CreateAuditLog(audit);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    private static void ValidateCommand(RegisterPatientCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Email))
            throw new InvalidOperationException("El email es obligatorio.");
        if (string.IsNullOrWhiteSpace(command.Password))
            throw new InvalidOperationException("La contraseña es obligatoria.");
        if (string.IsNullOrWhiteSpace(command.Name))
            throw new InvalidOperationException("El nombre es obligatorio.");
        if (string.IsNullOrWhiteSpace(command.Surname))
            throw new InvalidOperationException("El apellido es obligatorio.");
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(error => error.Description)));
        }
    }
}
