using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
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

        patient.Points += command.Points;
        patient.Level = ResolveLevel(patient.Points);

        if(patient.Points < 0) patient.Points = 0;

        await _repositoryPatientCommand.UpdatePatientAsync(patient);
        await _repositoryPatientCommand.SavePatientAsync();

        return new PatientPointsResponse
        {
            UserId = patient.UserId,
            PatientId = patient.Id,
            Points = patient.Points,
            Level = patient.Level
        };
    }

    private static string ResolveLevel(int points)
    {
        if (points <= 100)
        {
            return "Bronze";
        }

        if (points <= 300)
        {
            return "Silver";
        }

        if (points <= 600)
        {
            return "Gold";
        }

        return "Platinum";
    }
}
