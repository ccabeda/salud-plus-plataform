using Application.DTOs;
using Application.Exceptions;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Professionals.Queries;

namespace Application.UseCases.Professionals.Handlers;

public class GetProfessionalByIdQueryHandler : IGetProfessionalByIdQueryHandler
{
    private readonly IRepositoryProfessionalQuery _repositoryProfessionalQuery;

    public GetProfessionalByIdQueryHandler(IRepositoryProfessionalQuery repositoryProfessionalQuery)
    {
        _repositoryProfessionalQuery = repositoryProfessionalQuery;
    }

    public async Task<ProfessionalDetailResponse> Handle(GetProfessionalByIdQuery query)
    {
        var professional = await _repositoryProfessionalQuery.GetById(query.Id);
        if (professional is null)
        {
            throw new KeyNotFoundException("El profesional indicado no existe.");
        }

        if (!query.AllowCrossClinicAccess && query.RequesterClinicId.HasValue && professional.ClinicId != query.RequesterClinicId.Value)
        {
            throw new ForbiddenAccessException("No tenes permisos para acceder a este profesional.");
        }

        return professional;
    }
}
