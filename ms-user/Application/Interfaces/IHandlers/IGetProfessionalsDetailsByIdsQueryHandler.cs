using Application.DTOs;
using Application.UseCases.Professionals.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IHandlers
{
    public interface IGetProfessionalsDetailsByIdsQueryHandler
    {
        Task<List<ProfessionalDetailResponse>> Handle(GetProfessionalsDetailsByIdsQuery query);
    }
}
