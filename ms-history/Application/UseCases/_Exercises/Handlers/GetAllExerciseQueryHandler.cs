using Application.Interfaces.Handlers._IExercises;
using Application.Interfaces.Repositories;
using Application.UseCases._Exercises.Queries;
using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

using Application.DTOs;
using System;

namespace Application.UseCases._Exercises.Handlers
{
    public class GetAllExerciseQueryHandler : IGetAllExerciseQueryHandler
    {
        private readonly IExerciseRepository _repository;

        public GetAllExerciseQueryHandler(IExerciseRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagedResultDto<Exercise>> HandleAsync(GetAllExerciseQuery query)
        {
            var (items, totalCount) = await _repository.GetPagedAsync(query.PageNumber, query.PageSize);
            
            return new PagedResultDto<Exercise>
            {
                TotalItems = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize),
                CurrentPage = query.PageNumber,
                PageSize = query.PageSize,
                Items = items
            };
        }
    }
}