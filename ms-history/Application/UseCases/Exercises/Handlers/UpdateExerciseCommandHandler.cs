using Application.Interfaces.Handlers.Exercises;
using Application.Interfaces.Repositories;
using Application.UseCases.Exercises.Commands;
using Domain.Entities;

namespace Application.UseCases.Exercises.Handlers
{
    public class UpdateExerciseCommandHandler : IUpdateExerciseCommandHandler
    {
        private readonly IExerciseRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateExerciseCommandHandler(IExerciseRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task HandleAsync(UpdateExerciseCommand command)
        {
            var exercise = await _repository.GetByIdWithContentAsync(command.Id)
                ?? throw new KeyNotFoundException($"No se encontró el ejercicio con ID {command.Id}.");

            exercise.Update(command.Name, command.Description, command.Category, command.Type, command.Score);
            exercise.SetConfiguration(command.Configuration);

            await _repository.UpdateAsync(exercise);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
