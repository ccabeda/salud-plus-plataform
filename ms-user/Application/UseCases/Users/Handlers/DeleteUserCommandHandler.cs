using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.Interfaces.IServices;
using Application.Interfaces.Services;
using Application.UseCases.Users.Commands;
using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Application.UseCases.Users.Handlers;

public class DeleteUserCommandHandler : IDeleteUserCommandHandler
{
    private readonly UserManager<User> _userManager;
    private readonly IRepositoryProfessionalCommand _repositoryProfessionalCommand;
    private readonly IRepositoryPatientQuery _repositoryPatientQuery;
    private readonly IProfessionalAppointmentService _professionalAppointmentService;
    private readonly IAuditLogService _auditlogService;

    public DeleteUserCommandHandler(
        UserManager<User> userManager,
        IRepositoryProfessionalCommand repositoryProfessionalCommand,
        IRepositoryPatientQuery repositoryPatientQuery,
        IProfessionalAppointmentService professionalAppointmentService,
        IAuditLogService auditlogService)
    {
        _userManager = userManager;
        _repositoryProfessionalCommand = repositoryProfessionalCommand;
        _repositoryPatientQuery = repositoryPatientQuery;
        _professionalAppointmentService = professionalAppointmentService;
        _auditlogService = auditlogService;
    }

    public async Task Handle(DeleteUserCommand command)
    {
        var user = await _userManager.FindByIdAsync(command.Id.ToString());
        if (user is null)
        {
            throw new KeyNotFoundException("El usuario indicado no existe.");
        }

        if (command.RequesterClinicId.HasValue && user.ClinicId != command.RequesterClinicId.Value)
        {
            throw new InvalidOperationException("No se puede eliminar un usuario de otra clínica.");
        }

        var professional = await _repositoryProfessionalCommand.GetByUserId(user.Id);
        if (professional is not null && await _professionalAppointmentService.HasActiveAppointments(professional.Id))
        {
            throw new InvalidOperationException("No se puede borrar el profesional porque tiene turnos activos.");
        }

        var patient = await _repositoryPatientQuery.GetEntityByUserId(user.Id);
        if (patient is not null && await _professionalAppointmentService.PatientHasActiveAppointments(patient.Id))
        {
            throw new InvalidOperationException("No se puede borrar el paciente porque tiene turnos activos.");
        }


        var role = "";
        if (patient != null)
        {
            role = UserRoles.Patient;
        }
        if (professional != null)
        {
            role = UserRoles.Professional;
        }


        // 6. Auditor�a
        var audit = new CreateAuditLogRequest
        {
            UserId = user.ClinicId,
            Action = AuditAction.UserDelete.ToString(),
            EntityType = role,
            EntityId = user.Id.ToString(),
            Details = $"{{\"clinicId\":{user.ClinicId},\"concurrencyStamp\":\"{user.ConcurrencyStamp}\"}}"
        };
        var Alog = await _auditlogService.createAuditLog(audit);
        Console.WriteLine("called createAuditLog");

        var deleteResult = await _userManager.DeleteAsync(user);
        if (!deleteResult.Succeeded)
        {
            throw new InvalidOperationException(string.Join(" ", deleteResult.Errors.Select(error => error.Description)));
        }
    }
}
