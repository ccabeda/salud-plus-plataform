using Application.DTOs;
using Application.UseCases.Patients.Queries;

namespace Application.Interfaces.IHandlers;

public interface IGetPatientsByIdQueryHandler
{
    Task<List<PatientDetailResponse>> Handle(GetPatientsByIdQuery query);
}
