using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.Services;
using Application.UseCases.Patients.Commands;

namespace Application.UseCases.Patients.Handlers;

public class UpdatePatientPointsByUserIdCommandHandler : IUpdatePatientPointsByUserIdCommandHandler
{
    private readonly IRepositoryPatientQuery _repositoryPatientQuery;
    private readonly IRepositoryPatientCommand _repositoryPatientCommand;

    public UpdatePatientPointsByUserIdCommandHandler(
        IRepositoryPatientQuery repositoryPatientQuery,
        IRepositoryPatientCommand repositoryPatientCommand)
    {
        _repositoryPatientQuery = repositoryPatientQuery;
        _repositoryPatientCommand = repositoryPatientCommand;
    }

    public async Task<PatientPointsResponse> Handle(UpdatePatientPointsByUserIdCommand command)
    {
        var patient = await _repositoryPatientQuery.GetEntityByUserId(command.UserId)
            ?? await _repositoryPatientQuery.GetEntityById(command.UserId);

        if (patient is null)
        {
            throw new KeyNotFoundException("El usuario o paciente indicado no existe.");
        }

        patient.Points = PatientLevelService.NormalizePoints(patient.Points + command.Points);
        patient.Level = PatientLevelService.ResolveLevelName(patient.Points);

        _repositoryPatientCommand.UpdatePatient(patient);
        await _repositoryPatientCommand.SavePatientAsync();

        return new PatientPointsResponse
        {
            UserId = patient.UserId,
            PatientId = patient.Id,
            Points = patient.Points,
            Level = patient.Level
        };
    }

}
