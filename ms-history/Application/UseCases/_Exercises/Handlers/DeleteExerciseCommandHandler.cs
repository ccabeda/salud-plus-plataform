using Application.Interfaces.Handlers._IExercises;
using Application.Interfaces.Repositories;
using Application.UseCases._Exercises.Commands;
using System.Threading.Tasks;

namespace Application.UseCases._Exercises.Handlers
{
    public class DeleteExerciseCommandHandler : IDeleteExerciseCommandHandler
    {
        private readonly IExerciseRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteExerciseCommandHandler(IExerciseRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task HandleAsync(DeleteExerciseCommand command)
        {
            var exercise = await _repository.GetByIdAsync(command.Id);
            if (exercise != null)
            {
                await _repository.DeleteAsync(exercise);
                await _unitOfWork.SaveChangesAsync();
            }
        }
    }
}