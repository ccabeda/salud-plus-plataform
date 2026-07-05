using Application.Interfaces.Handlers._IMedicalHistories;
using Application.Interfaces.Repositories;
using Application.UseCases._MedicalHistories.Commands;
using System.Threading.Tasks;

namespace Application.UseCases._MedicalHistories.Handlers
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
            var history = await _repository.GetByIdAsync(command.Id);
            if (history != null)
            {
                await _repository.DeleteAsync(history);
                await _unitOfWork.SaveChangesAsync();
            }
        }
    }
}