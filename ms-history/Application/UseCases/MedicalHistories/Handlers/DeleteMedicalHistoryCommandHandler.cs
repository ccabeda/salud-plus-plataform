using Application.Interfaces.Handlers.MedicalHistories;
using Application.Interfaces.Repositories;
using Application.UseCases.MedicalHistories.Commands;
using System.Threading.Tasks;

namespace Application.UseCases.MedicalHistories.Handlers
{
    public class DeleteMedicalHistoryCommandHandler : IDeleteMedicalHistoryCommandHandler
    {
        private readonly IMedicalHistoryRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteMedicalHistoryCommandHandler(IMedicalHistoryRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task HandleAsync(DeleteMedicalHistoryCommand command)
        {
            var history = await _repository.GetByIdAsync(command.Id)
                ?? throw new KeyNotFoundException($"No se encontró el historial médico con ID {command.Id}.");

            await _repository.DeleteAsync(history);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
