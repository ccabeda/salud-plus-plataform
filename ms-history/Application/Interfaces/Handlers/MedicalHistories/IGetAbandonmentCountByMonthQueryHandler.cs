using Application.DTOs;
using Application.UseCases.MedicalHistories.Queries;

namespace Application.Interfaces.Handlers.MedicalHistories
{
    public interface IGetAbandonmentCountByMonthQueryHandler
    {
        Task<AbandonmentCountDto> HandleAsync(GetAbandonmentCountByMonthQuery query);
    }
}