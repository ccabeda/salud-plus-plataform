using Application.DTOs;
using Application.UseCases.Patients.Commands;

namespace Application.Interfaces.IHandlers;

public interface IUpdatePatientPointsByUserIdCommandHandler
{
    Task<PatientPointsResponse> Handle(UpdatePatientPointsByUserIdCommand command);
}
