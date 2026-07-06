using Application.Interfaces.Handlers.MedicalHistories;
using Application.Interfaces.Repositories;
using Application.UseCases.MedicalHistories.Commands;
using System.Threading.Tasks;

namespace Application.UseCases.MedicalHistories.Handlers
{
    public class UpdateMedicalHistoryCommandHandler : IUpdateMedicalHistoryCommandHandler
    {
        private readonly IMedicalHistoryRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateMedicalHistoryCommandHandler(IMedicalHistoryRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task HandleAsync(UpdateMedicalHistoryCommand command)
        {
            var history = await _repository.GetByIdAsync(command.Id)
                ?? throw new KeyNotFoundException($"No se encontró el historial médico con ID {command.Id}.");

            history.Update(
                command.PatientId,
                command.ProfessionalId,
                command.Details,
                command.ExerciseId,
                command.Complete,
                command.Failed,
                command.EndAt,
                command.AudioData);

            await _repository.UpdateAsync(history);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
