using Application.DTOs;
using Application.Interfaces.Handlers._IMedicalHistories;
using Application.Interfaces.Repositories;
using Application.UseCases._MedicalHistories.Queries;

namespace Application.UseCases._MedicalHistories.Handlers
{
    public class GetAbandonmentCountByMonthQueryHandler : IGetAbandonmentCountByMonthQueryHandler
    {
        private readonly IMedicalHistoryRepository _repository;

        public GetAbandonmentCountByMonthQueryHandler(IMedicalHistoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<AbandonmentCountDto> HandleAsync(GetAbandonmentCountByMonthQuery query)
        {
            if (query.Year < 2000)
            {
                throw new ArgumentException("El año ingresado no es válido.");
            }

            if (query.Month < 1 || query.Month > 12)
            {
                throw new ArgumentException("El mes debe estar entre 1 y 12.");
            }

            var count = await _repository.GetAbandonmentCountByMonthAsync(query.Year, query.Month);

            return new AbandonmentCountDto
            {
                Year = query.Year,
                Month = query.Month,
                AbandonmentCount = count
            };
        }
    }
}