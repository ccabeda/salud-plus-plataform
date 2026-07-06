using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ExerciseRepository : IExerciseRepository
{
    private readonly AppDbContext _context;

    public ExerciseRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Exercise exercise)
    {
        await _context.Exercises.AddAsync(exercise);
    }

    public async Task<Exercise?> GetByIdAsync(int id)
    {
        return await _context.Exercises.FindAsync(id);
    }

    public async Task<Exercise?> GetByIdWithContentAsync(int id)
    {
        return await _context.Exercises
            .Include(exercise => exercise.Content)
            .FirstOrDefaultAsync(exercise => exercise.Id == id);
    }

    public async Task<IEnumerable<Exercise>> GetByCategoryAsync(string category)
    {
        return await _context.Exercises
            .AsNoTracking()
            .Where(exercise => exercise.Category == category)
            .ToListAsync();
    }

    public async Task<IEnumerable<Exercise>> GetAllAsync()
    {
        return await _context.Exercises
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<(IEnumerable<Exercise> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize)
    {
        var query = _context.Exercises.AsNoTracking();
        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public Task UpdateAsync(Exercise exercise)
    {
        _context.Exercises.Update(exercise);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Exercise exercise)
    {
        _context.Exercises.Remove(exercise);
        return Task.CompletedTask;
    }
}
