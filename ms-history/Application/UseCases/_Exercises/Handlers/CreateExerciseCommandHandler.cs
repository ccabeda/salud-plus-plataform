using Application.Interfaces.Handlers._IExercises;
using Application.Interfaces.Repositories;
using Application.UseCases._Exercises.Commands;
using Domain.Entities;
using System.Threading.Tasks;

namespace Application.UseCases._Exercises.Handlers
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
            var exercise = new Exercise
            {
                Name = command.Name,
                Description = command.Description,
                Category = command.Category,
                Score = command.Score
            };

            await _repository.AddAsync(exercise);
            await _unitOfWork.SaveChangesAsync();
            return exercise.Id;
        }
    }
}