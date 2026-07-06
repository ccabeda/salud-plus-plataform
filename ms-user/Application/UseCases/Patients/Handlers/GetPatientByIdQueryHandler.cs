using Application.DTOs;
using Application.Exceptions;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Patients.Queries;

namespace Application.UseCases.Patients.Handlers;

public class GetPatientByIdQueryHandler : IGetPatientByIdQueryHandler
{
    private readonly IRepositoryPatientQuery _repositoryPatientQuery;

    public GetPatientByIdQueryHandler(IRepositoryPatientQuery repositoryPatientQuery)
    {
        _repositoryPatientQuery = repositoryPatientQuery;
    }

    public async Task<PatientDetailResponse> Handle(GetPatientByIdQuery query)
    {
        var patient = await _repositoryPatientQuery.GetById(query.Id);
        if (patient is null)
        {
            throw new KeyNotFoundException("El paciente indicado no existe.");
        }

        if (!query.AllowCrossClinicAccess && query.RequesterClinicId.HasValue && patient.ClinicId != query.RequesterClinicId.Value)
        {
            throw new ForbiddenAccessException("No tenes permisos para acceder a este paciente.");
        }

        return patient;
    }
}
