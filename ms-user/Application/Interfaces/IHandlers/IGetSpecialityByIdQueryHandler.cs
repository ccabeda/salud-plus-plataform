using Application.DTOs;
using Application.UseCases.Specialities.Queries;

namespace Application.Interfaces.IHandlers;

public interface IGetSpecialityByIdQueryHandler
{
    Task<SpecialityResponse> Handle(GetSpecialityByIdQuery query);
}
