using Application.UseCases.Patients.Commands;

namespace Application.Interfaces.IHandlers;

public interface IDeletePatientCommandHandler
{
    Task Handle(DeletePatientCommand command);
}
