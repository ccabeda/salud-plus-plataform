using Application.Interfaces.Handlers.Exercises;
using Application.Interfaces.Repositories;
using Application.UseCases.Exercises.Commands;
using System.Threading.Tasks;

namespace Application.UseCases.Exercises.Handlers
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
            var exercise = await _repository.GetByIdAsync(command.Id)
                ?? throw new KeyNotFoundException($"No se encontró el ejercicio con ID {command.Id}.");

            await _repository.DeleteAsync(exercise);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
