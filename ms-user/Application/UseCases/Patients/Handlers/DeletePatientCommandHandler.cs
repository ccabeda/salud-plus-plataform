using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.IQuery;
using Application.Interfaces.IServices;
using Application.Interfaces.Services;
using Application.UseCases.Patients.Commands;
using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;
using System.Data;


namespace Application.UseCases.Patients.Handlers;

public class DeletePatientCommandHandler : IDeletePatientCommandHandler
{
    private readonly UserManager<User> _userManager;
    private readonly IRepositoryPatientQuery _repositoryPatientQuery;
    private readonly IProfessionalAppointmentService _professionalAppointmentService;
    private readonly IAuditLogService _auditlogService;

    public DeletePatientCommandHandler(
        UserManager<User> userManager,
        IRepositoryPatientQuery repositoryPatientQuery,
        IProfessionalAppointmentService professionalAppointmentService,
        IAuditLogService auditlogService)
    {
        _userManager = userManager;
        _repositoryPatientQuery = repositoryPatientQuery;
        _professionalAppointmentService = professionalAppointmentService;
        _auditlogService = auditlogService;
    }

    public async Task Handle(DeletePatientCommand command)
    {
        var user = await _userManager.FindByIdAsync(command.Id.ToString());
        if (user is null)
        {
            throw new KeyNotFoundException("El paciente indicado no existe.");
        }

        var patient = await _repositoryPatientQuery.GetEntityByUserId(user.Id);
        if (patient is not null && await _professionalAppointmentService.PatientHasActiveAppointments(patient.Id))
        {
            throw new InvalidOperationException("No se puede borrar el paciente porque tiene turnos activos.");
        }

        var role = "";
        if (user.Patient != null)
        {
            role = UserRoles.Patient;
        }
        else
        {
            role = UserRoles.Professional;
        }
 
        // 6. Auditoría
        var audit = new CreateAuditLogRequest
        {
            UserId = user.ClinicId,
            Action = AuditAction.UserDelete.ToString(),
            EntityType = role,
            //EntityType = UserRoles.Patient,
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
