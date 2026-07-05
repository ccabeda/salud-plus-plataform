using Application.UseCases._MedicalHistories.Queries;
using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

using Application.DTOs;

namespace Application.Interfaces.Handlers._IMedicalHistories
{
    public interface IGetMedicalHistoryByPatientIdQueryHandler
    {
        Task<PagedResultDto<MedicalHistory>> HandleAsync(GetMedicalHistoryByPatientIdQuery query);
    }
}
