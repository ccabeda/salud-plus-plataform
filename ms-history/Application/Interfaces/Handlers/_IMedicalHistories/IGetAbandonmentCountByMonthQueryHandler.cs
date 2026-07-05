using Application.DTOs;
using Application.UseCases._MedicalHistories.Queries;

namespace Application.Interfaces.Handlers._IMedicalHistories
{
    public interface IGetAbandonmentCountByMonthQueryHandler
    {
        Task<AbandonmentCountDto> HandleAsync(GetAbandonmentCountByMonthQuery query);
    }
}