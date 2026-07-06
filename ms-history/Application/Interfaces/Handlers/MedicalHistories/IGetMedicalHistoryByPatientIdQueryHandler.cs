using Application.UseCases.MedicalHistories.Queries;
using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

using Application.DTOs;

namespace Application.Interfaces.Handlers.MedicalHistories
{
    public interface IGetMedicalHistoryByPatientIdQueryHandler
    {
        Task<PagedResultDto<MedicalHistory>> HandleAsync(GetMedicalHistoryByPatientIdQuery query);
    }
}
