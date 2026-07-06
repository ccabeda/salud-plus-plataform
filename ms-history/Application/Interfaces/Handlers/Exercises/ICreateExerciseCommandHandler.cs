using Application.UseCases.Exercises.Commands;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers.Exercises
{
    public interface ICreateExerciseCommandHandler
    {
        Task<int> HandleAsync(CreateExerciseCommand command);
    }
}
