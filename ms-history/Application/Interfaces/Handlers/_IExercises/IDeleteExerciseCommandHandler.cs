using Application.UseCases._Exercises.Commands;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers._IExercises
{
    public interface IDeleteExerciseCommandHandler
    {
        Task HandleAsync(DeleteExerciseCommand command);
    }
}
