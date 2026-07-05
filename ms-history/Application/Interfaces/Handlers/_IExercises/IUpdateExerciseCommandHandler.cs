using Application.UseCases._Exercises.Commands;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers._IExercises
{
    public interface IUpdateExerciseCommandHandler
    {
        Task HandleAsync(UpdateExerciseCommand command);
    }
}
