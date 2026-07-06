using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Patients.Queries;

namespace Application.UseCases.Patients.Handlers;

public class GetPatientsDetailsByIdsQueryHandler : IGetPatientsDetailsByIdsQueryHandler
{
    private readonly IRepositoryPatientQuery _repositoryPatientQuery;

    public GetPatientsDetailsByIdsQueryHandler(IRepositoryPatientQuery repositoryPatientQuery)
    {
        _repositoryPatientQuery = repositoryPatientQuery;
    }

    public async Task<List<PatientDetailResponse>> Handle(GetPatientsDetailsByIdsQuery query)
    {
        if (query.PatientIds == null || !query.PatientIds.Any())
        {
            throw new ArgumentException("Debe enviar al menos un id de paciente.");
        }

        var validIds = query.PatientIds
            .Where(id => id > 0)
            .Distinct()
            .ToList();

        if (!validIds.Any())
        {
            throw new ArgumentException("No hay ids de pacientes válidos.");
        }

        var patients = await _repositoryPatientQuery.GetByIds(validIds);

        if (!query.AllowCrossClinicAccess && query.RequesterClinicId.HasValue)
        {
            patients = patients
                .Where(patient => patient.ClinicId == query.RequesterClinicId.Value)
                .ToList();
        }

        return patients;
    }
}
