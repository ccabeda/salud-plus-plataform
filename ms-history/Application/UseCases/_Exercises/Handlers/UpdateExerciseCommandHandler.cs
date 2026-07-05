using Application.Interfaces.Handlers._IExercises;
using Application.Interfaces.Repositories;
using Application.UseCases._Exercises.Commands;
using System.Reflection.Metadata;
using System.Threading.Tasks;

namespace Application.UseCases._Exercises.Handlers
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
            var exercise = await _repository.GetByIdAsync(command.Id);
            if (exercise != null)
            {
                exercise.Name = command.Name;
                exercise.Description = command.Description;
                exercise.Category  = command.Category;
                exercise.Score = command.Score;

                await _repository.UpdateAsync(exercise);
                await _unitOfWork.SaveChangesAsync();
            }
        }
    }
}