using Application.UseCases.Exercises.Queries;
using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

using Application.DTOs;

namespace Application.Interfaces.Handlers.Exercises
{
    public interface IGetAllExerciseQueryHandler
    {
        Task<PagedResultDto<Exercise>> HandleAsync(GetAllExerciseQuery query);
    }
}
