using Application.DTOs;
using Application.UseCases.Professionals.Queries;

namespace Application.Interfaces.IHandlers;

public interface IGetProfessionalSpecialityPriceByIdQueryHandler
{
    Task<ProfessionalSpecialityPriceByIdResponse> Handle(GetProfessionalSpecialityPriceByIdQuery query);
}
