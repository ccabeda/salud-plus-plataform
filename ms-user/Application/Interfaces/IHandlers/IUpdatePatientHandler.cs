using Application.DTOs;
using Application.UseCases.Patients.Commands;
using Application.UseCases.Users.Commands;

namespace Application.Interfaces.IHandlers;

public interface IUpdatePatientHandler
{
    Task<PatientUpdatedResponse> Handle(UpdatePatientCommand command);
}
