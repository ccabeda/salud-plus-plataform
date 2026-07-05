using Application.DTOs;
using Application.UseCases.Patients.Queries;

namespace Application.Interfaces.IHandlers;

public interface IGetPatientByIdQueryHandler
{
    Task<PatientDetailResponse> Handle(GetPatientByIdQuery query);
}
