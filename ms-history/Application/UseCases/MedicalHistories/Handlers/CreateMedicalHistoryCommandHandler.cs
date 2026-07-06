using Application.Interfaces.Handlers.MedicalHistories;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.UseCases.MedicalHistories.Commands;
using Domain.Entities;

namespace Application.UseCases.MedicalHistories.Handlers
{
    public class CreateMedicalHistoryCommandHandler : ICreateMedicalHistoryCommandHandler
    {
        private readonly IMedicalHistoryRepository _repository;
        private readonly IExerciseRepository _exerciseRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateTimeProvider _dateTimeProvider;


        public CreateMedicalHistoryCommandHandler(
            IMedicalHistoryRepository repository,
            IExerciseRepository exerciseRepository,
            IUnitOfWork unitOfWork,
            IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _exerciseRepository = exerciseRepository;
            _unitOfWork = unitOfWork;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<int> HandleAsync(CreateMedicalHistoryCommand command)
        {

            if (command.ExerciseId.HasValue)
            {
                var exercise = await _exerciseRepository.GetByIdAsync(command.ExerciseId.Value);

                if (exercise == null)
                {
                    throw new ArgumentException($"No existe un ejercicio con ID {command.ExerciseId.Value}.");
                }
            }

            var history = MedicalHistory.Create(
                command.PatientId,
                command.ProfessionalId,
                command.Details,
                command.ExerciseId,
                _dateTimeProvider.UtcNow,
                command.Complete);

            await _repository.AddAsync(history);
            await _unitOfWork.SaveChangesAsync();
            return history.Id;
        }
    }
}
