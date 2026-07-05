using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Patients.Commands;

namespace Application.UseCases.Patients.Handlers;

public class UpdatePatientHandler : IUpdatePatientHandler
{
    private readonly IRepositoryPatientQuery _repositoryPatientQuery;
    private readonly IRepositoryPatientCommand _repositoryPatientCommand;

    public UpdatePatientHandler(
        IRepositoryPatientQuery repositoryPatientQuery,
        IRepositoryPatientCommand repositoryPatientCommand)
    {
        _repositoryPatientQuery = repositoryPatientQuery;
        _repositoryPatientCommand = repositoryPatientCommand;
    }

    public async Task<PatientUpdatedResponse> Handle(UpdatePatientCommand command)
    {
        var patient = await _repositoryPatientQuery.GetEntityById(command.Id);
        if (patient is null)
        {
            throw new KeyNotFoundException("El paciente indicado no existe.");
        }

        patient.BirthDate = command.DateOfBirth;
        patient.HealthInsurance = command.HealthInsurance;
        patient.Points = command.Points;
        patient.Level = command.PatientLevel.ToString();

        await _repositoryPatientCommand.UpdatePatientAsync(patient);
        await _repositoryPatientCommand.SavePatientAsync();

        return new PatientUpdatedResponse
        {
            Id = patient.Id,
            UserId = patient.UserId,
            DateOfBirth = patient.BirthDate,
            HealthInsurance = patient.HealthInsurance,
            Points = patient.Points,
            PatientLevel = command.PatientLevel
        };
    }
}
