using Application.Interfaces.Handlers._IExercises;
using Application.Interfaces.Repositories;
using Application.UseCases._Exercises.Queries;
using Domain.Entities;
using System.Threading.Tasks;

namespace Application.UseCases._Exercises.Handlers
{
    public class GetExerciseByIdQueryHandler : IGetExerciseByIdQueryHandler
    {
        private readonly IExerciseRepository _repository;

        public GetExerciseByIdQueryHandler(IExerciseRepository repository)
        {
            _repository = repository;
        }

        public async Task<Exercise?> HandleAsync(GetExerciseByIdQuery query)
        {
            return await _repository.GetByIdAsync(query.Id);
        }
    }
}