using Application.Interfaces.Handlers._IMedicalHistories;
using Application.Interfaces.Repositories;
using Application.UseCases._MedicalHistories.Queries;
using Domain.Entities;
using System.Threading.Tasks;

namespace Application.UseCases._MedicalHistories.Handlers
{
    public class GetMedicalHistoryByIdQueryHandler : IGetMedicalHistoryByIdQueryHandler
    {
        private readonly IMedicalHistoryRepository _repository;

        public GetMedicalHistoryByIdQueryHandler(IMedicalHistoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<MedicalHistory?> HandleAsync(GetMedicalHistoryByIdQuery query)
        {
            return await _repository.GetByIdAsync(query.Id);
        }
    }
}