using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Professionals.Queries;

namespace Application.UseCases.Professionals.Handlers;

public class GetProfessionalSpecialityPriceByIdQueryHandler : IGetProfessionalSpecialityPriceByIdQueryHandler
{
    private readonly IRepositoryProfessionalQuery _repositoryProfessionalQuery;
    private readonly IRepositorySpecialityQuery _repositorySpecialityQuery;

    public GetProfessionalSpecialityPriceByIdQueryHandler(IRepositoryProfessionalQuery repositoryProfessionalQuery, IRepositorySpecialityQuery repositorySpecialityQuery)
    {
        _repositoryProfessionalQuery = repositoryProfessionalQuery;
        _repositorySpecialityQuery = repositorySpecialityQuery;
    }
    public async Task<ProfessionalSpecialityPriceByIdResponse> Handle(GetProfessionalSpecialityPriceByIdQuery query)
    {
        var professional = await _repositoryProfessionalQuery.GetById(query.Id);
        if (professional is null)
        {
            throw new KeyNotFoundException("El profesional indicado no existe.");
        }
        var speciaityId = professional.SpecialityId;
        var speciality = await _repositorySpecialityQuery.GetById(speciaityId);

        if (speciality is null)
        {
            throw new KeyNotFoundException("El profesional indicado no existe.");
        }

        var price = new ProfessionalSpecialityPriceByIdResponse { ProfessionalId = professional.ProfessionalId , Price = speciality.Price};
        return price;
    }
}
