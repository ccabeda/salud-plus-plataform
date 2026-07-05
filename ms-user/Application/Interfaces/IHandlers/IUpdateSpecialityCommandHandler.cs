using Application.DTOs;
using Application.UseCases.Specialities.Commands;

namespace Application.Interfaces.IHandlers;

public interface IUpdateSpecialityCommandHandler
{
    Task<SpecialityResponse> Handle(UpdateSpecialityCommand command);
}
