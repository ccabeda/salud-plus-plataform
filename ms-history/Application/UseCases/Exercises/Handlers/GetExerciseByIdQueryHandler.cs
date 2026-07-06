using Application.Interfaces.Handlers.Exercises;
using Application.Interfaces.Repositories;
using Application.UseCases.Exercises.Queries;
using Domain.Entities;
using System.Threading.Tasks;

namespace Application.UseCases.Exercises.Handlers
{
    public class GetExerciseByIdQueryHandler : IGetExerciseByIdQueryHandler
    {
        private readonly IExerciseRepository _repository;

        public GetExerciseByIdQueryHandler(IExerciseRepository repository)
        {
            _repository = repository;
        }

        public async Task<Exercise> HandleAsync(GetExerciseByIdQuery query)
        {
            return await _repository.GetByIdAsync(query.Id)
                ?? throw new KeyNotFoundException($"No se encontró el ejercicio con ID {query.Id}.");
        }
    }
}
