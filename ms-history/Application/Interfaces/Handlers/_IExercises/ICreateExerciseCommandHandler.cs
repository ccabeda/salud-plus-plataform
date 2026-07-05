using Application.UseCases._Exercises.Commands;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers._IExercises
{
    public interface ICreateExerciseCommandHandler
    {
        Task<int> HandleAsync(CreateExerciseCommand command);
    }
}
