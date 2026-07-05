using Application.DTOs;
using Application.UseCases.Specialities.Commands;

namespace Application.Interfaces.IHandlers;

public interface ICreateSpecialityCommandHandler
{
    Task<SpecialityResponse> Handle(CreateSpecialityCommand command);
}
