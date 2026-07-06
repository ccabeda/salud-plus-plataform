using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Professionals.Queries;

namespace Application.UseCases.Professionals.Handlers;

public class GetProfessionalsDetailsByIdsQueryHandler : IGetProfessionalsDetailsByIdsQueryHandler
{
    private readonly IRepositoryProfessionalQuery _repositoryProfessionalQuery;

    public GetProfessionalsDetailsByIdsQueryHandler(IRepositoryProfessionalQuery repositoryProfessionalQuery)
    {
        _repositoryProfessionalQuery = repositoryProfessionalQuery;
    }

    public async Task<List<ProfessionalDetailResponse>> Handle(GetProfessionalsDetailsByIdsQuery query)
    {
        if (query.ProfessionalIds == null || !query.ProfessionalIds.Any())
        {
            throw new ArgumentException("Debe enviar al menos un id de profesional.");
        }

        var validIds = query.ProfessionalIds
            .Where(id => id > 0)
            .Distinct()
            .ToList();

        if (!validIds.Any())
        {
            throw new ArgumentException("No hay ids de profesionales válidos.");
        }

        var professionals = await _repositoryProfessionalQuery.GetByIds(validIds);

        if (!query.AllowCrossClinicAccess && query.RequesterClinicId.HasValue)
        {
            professionals = professionals
                .Where(professional => professional.ClinicId == query.RequesterClinicId.Value)
                .ToList();
        }

        return professionals;
    }
}
