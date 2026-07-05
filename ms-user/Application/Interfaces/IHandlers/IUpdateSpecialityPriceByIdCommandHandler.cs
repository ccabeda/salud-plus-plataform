using Application.DTOs;
using Application.UseCases.Specialities.Commands;

namespace Application.Interfaces.IHandlers;

public interface IUpdateSpecialityPriceByIdCommandHandler
{
    Task<SpecialityResponse> Handle(UpdateSpecialityPriceByIdCommand command);
}
