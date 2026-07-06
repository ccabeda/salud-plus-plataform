using Application.Interfaces.Handlers.MedicalHistories;
using Application.Interfaces.Repositories;
using Application.UseCases.MedicalHistories.Queries;
using Domain.Entities;
using System.Threading.Tasks;

namespace Application.UseCases.MedicalHistories.Handlers
{
    public class GetMedicalHistoryByIdQueryHandler : IGetMedicalHistoryByIdQueryHandler
    {
        private readonly IMedicalHistoryRepository _repository;

        public GetMedicalHistoryByIdQueryHandler(IMedicalHistoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<MedicalHistory> HandleAsync(GetMedicalHistoryByIdQuery query)
        {
            return await _repository.GetByIdAsync(query.Id)
                ?? throw new KeyNotFoundException($"No se encontró el historial médico con ID {query.Id}.");
        }
    }
}
