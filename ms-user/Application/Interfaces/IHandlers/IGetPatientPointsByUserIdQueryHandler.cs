using Application.DTOs;
using Application.UseCases.Patients.Queries;

namespace Application.Interfaces.IHandlers;

public interface IGetPatientPointsByUserIdQueryHandler
{
    Task<PatientPointsResponse> Handle(GetPatientPointsByUserIdQuery query);
}
