using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Professionals.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Professionals.Handlers
{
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
                throw new ArgumentException("Debe enviar al menos un id de profesional.");

            var validIds = query.ProfessionalIds
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            if (!validIds.Any())
                throw new ArgumentException("No hay ids de profesionales válidos.");

            return await _repositoryProfessionalQuery.GetByIds(validIds);
        }
    }
}
