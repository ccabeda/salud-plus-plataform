using Application.UseCases.Exercises.Queries;
using Domain.Entities;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers.Exercises
{
    public interface IGetExerciseByIdQueryHandler
    {
        Task<Exercise> HandleAsync(GetExerciseByIdQuery query);
    }
}
