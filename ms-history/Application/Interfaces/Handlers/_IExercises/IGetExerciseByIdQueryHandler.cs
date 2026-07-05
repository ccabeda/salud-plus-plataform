using Application.UseCases._Exercises.Queries;
using Domain.Entities;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers._IExercises
{
    public interface IGetExerciseByIdQueryHandler
    {
        Task<Exercise?> HandleAsync(GetExerciseByIdQuery query);
    }
}
