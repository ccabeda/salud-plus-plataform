using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Patients.Queries;

namespace Application.UseCases.Patients.Handlers;

public class GetPatientPointsByUserIdQueryHandler : IGetPatientPointsByUserIdQueryHandler
{
    private readonly IRepositoryPatientQuery _repositoryPatientQuery;

    public GetPatientPointsByUserIdQueryHandler(IRepositoryPatientQuery repositoryPatientQuery)
    {
        _repositoryPatientQuery = repositoryPatientQuery;
    }

    public async Task<PatientPointsResponse> Handle(GetPatientPointsByUserIdQuery query)
    {
        var patient = await _repositoryPatientQuery.GetEntityByUserId(query.UserId);
        if (patient is null)
        {
            throw new KeyNotFoundException("El usuario indicado no tiene un paciente asociado.");
        }

        return new PatientPointsResponse
        {
            UserId = patient.UserId,
            PatientId = patient.Id,
            Points = patient.Points,
            Level = patient.Level
        };
    }
}
