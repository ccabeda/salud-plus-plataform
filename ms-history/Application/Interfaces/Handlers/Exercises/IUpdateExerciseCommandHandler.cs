using Application.UseCases.Exercises.Commands;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers.Exercises
{
    public interface IUpdateExerciseCommandHandler
    {
        Task HandleAsync(UpdateExerciseCommand command);
    }
}
