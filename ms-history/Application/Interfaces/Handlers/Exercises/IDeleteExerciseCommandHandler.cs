using Application.UseCases.Exercises.Commands;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers.Exercises
{
    public interface IDeleteExerciseCommandHandler
    {
        Task HandleAsync(DeleteExerciseCommand command);
    }
}
