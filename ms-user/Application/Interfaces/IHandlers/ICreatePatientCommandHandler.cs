using Application.DTOs;
using Application.UseCases.Patients.Commands;

namespace Application.Interfaces.IHandlers;

public interface ICreatePatientCommandHandler
{
    Task<UserCreatedByAdminResponse> Handle(CreatePatientCommand command);
}
