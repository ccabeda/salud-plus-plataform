using Application.Interfaces.Handlers._IMedicalHistories;
using Application.Interfaces.Repositories;
using Application.UseCases._MedicalHistories.Commands;
using System.Threading.Tasks;

namespace Application.UseCases._MedicalHistories.Handlers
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
            var history = await _repository.GetByIdAsync(command.Id);

            if (history != null)
            {
                history.PatientId = command.PatientId;
                history.ProfessionalId = command.ProfessionalId;
                history.Details = command.Details;
                history.ExerciseId = command.ExerciseId;
                history.Complete = command.Complete;
                history.Failed = command.Failed;
                history.EndAt = command.EndAt;

                if (command.AudioData != null && command.AudioData.Length > 0)
                {
                    history.AudioData = command.AudioData;
                }

                await _repository.UpdateAsync(history);
                await _unitOfWork.SaveChangesAsync();
            }
        }
    }
}
