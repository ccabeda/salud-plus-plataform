using Application.UseCases.Patients.Commands;

namespace Application.Interfaces.IHandlers;

public interface IRegisterPatientCommandHandler
{
    Task HandleAsync(RegisterPatientCommand command);
}
