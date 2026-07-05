using Application.Interfaces.Handlers._IMedicalHistories;
using Application.Interfaces.Repositories;
using Application.UseCases._MedicalHistories.Commands;
using Domain.Entities;
using System;
using System.Threading.Tasks;

namespace Application.UseCases._MedicalHistories.Handlers
{
    public class CreateMedicalHistoryCommandHandler : ICreateMedicalHistoryCommandHandler
    {
        private readonly IMedicalHistoryRepository _repository;
        private readonly IExerciseRepository _exerciseRepository;
        private readonly IUnitOfWork _unitOfWork;


        public CreateMedicalHistoryCommandHandler(
            IMedicalHistoryRepository repository,
            IExerciseRepository exerciseRepository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _exerciseRepository = exerciseRepository;
            _unitOfWork = unitOfWork;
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

            var history = new MedicalHistory
            {
                PatientId = command.PatientId,
                ProfessionalId = command.ProfessionalId,
                Details = command.Details,
                ExerciseId = command.ExerciseId,
                CreatedAt = DateTime.UtcNow,
                Complete = command.Complete
            };

            await _repository.AddAsync(history);
            await _unitOfWork.SaveChangesAsync();
            return history.Id;
        }
    }
}
