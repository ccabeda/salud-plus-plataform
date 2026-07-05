using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Specialities.Queries;

namespace Application.UseCases.Specialities.Handlers;

public class GetSpecialityByIdQueryHandler : IGetSpecialityByIdQueryHandler
{
    private readonly IRepositorySpecialityQuery _repositorySpecialityQuery;

    public GetSpecialityByIdQueryHandler(IRepositorySpecialityQuery repositorySpecialityQuery)
    {
        _repositorySpecialityQuery = repositorySpecialityQuery;
    }

    public async Task<SpecialityResponse> Handle(GetSpecialityByIdQuery query)
    {
        var speciality = await _repositorySpecialityQuery.GetById(query.Id);
        if (speciality is null)
        {
            throw new KeyNotFoundException("La especialidad indicada no existe.");
        }

        return new SpecialityResponse
        {
            Id = speciality.Id,
            DisciplineId = speciality.DisciplineId,
            Name = speciality.Name,
            Description = speciality.Description,
            Price = speciality.Price
        };
    }
}
