using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Patients.Queries;

namespace Application.UseCases.Patients.Handlers;

public class GetPatientsByIdQueryHandler : IGetPatientsByIdQueryHandler
{
    private readonly IRepositoryPatientQuery _patientQueryRepository;
    public GetPatientsByIdQueryHandler(IRepositoryPatientQuery patientQueryRepository)
    {
        _patientQueryRepository = patientQueryRepository;
    }
    public async Task<List<PatientDetailResponse>> Handle(GetPatientsByIdQuery query)
    {
        
        var patients = await _patientQueryRepository.GetAllClinicPatients(query.ClinicId);
        return patients;
    }
}
