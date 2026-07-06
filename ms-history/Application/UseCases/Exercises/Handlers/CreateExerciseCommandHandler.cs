using Application.Interfaces.Handlers.Exercises;
using Application.Interfaces.Repositories;
using Application.UseCases.Exercises.Commands;
using Domain.Entities;
using System.Threading.Tasks;

namespace Application.UseCases.Exercises.Handlers
{
    public class CreateExerciseCommandHandler : ICreateExerciseCommandHandler
    {
        private readonly IExerciseRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateExerciseCommandHandler(IExerciseRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<int> HandleAsync(CreateExerciseCommand command)
        {
            var exercise = new Exercise();
            exercise.Update(command.Name, command.Description, command.Category, command.Type, command.Score);
            exercise.SetConfiguration(command.Configuration);

            await _repository.AddAsync(exercise);
            await _unitOfWork.SaveChangesAsync();
            return exercise.Id;
        }
    }
}
