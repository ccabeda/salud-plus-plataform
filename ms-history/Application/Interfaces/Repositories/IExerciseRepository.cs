using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories
{
    public interface IExerciseRepository
    {
        Task AddAsync(Exercise exercise);
        Task<Exercise?> GetByIdAsync(int id);
        Task<Exercise?> GetByIdWithContentAsync(int id);
        Task<IEnumerable<Exercise>> GetByCategoryAsync(string category);
        Task<IEnumerable<Exercise>> GetAllAsync();
        Task<(IEnumerable<Exercise> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize);
        Task UpdateAsync(Exercise exercise);
        Task DeleteAsync(Exercise exercise);
    }
}
