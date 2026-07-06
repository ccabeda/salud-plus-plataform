using Application.DTOs;
using Application.Interfaces.IRepository.IQuery;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Query;

public class RepositoryDisciplineQuery : IRepositoryDisciplineQuery
{
    private readonly ApplicationDbContext _context;

    public RepositoryDisciplineQuery(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Discipline?> GetById(int id)
    {
        return await _context.Disciplines.FirstOrDefaultAsync(discipline => discipline.Id == id);
    }

    public async Task<bool> HasSpecialities(int id)
    {
        return await _context.Specialities
            .AsNoTracking()
            .AnyAsync(speciality => speciality.DisciplineId == id);
    }

    public async Task<PagedResultResponse<DisciplineResponse>> GetDisciplines(string? name, string? description, int page, int pageSize)
    {
        var query = _context.Disciplines
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(name))
        {
            query = query.Where(discipline => discipline.Name.Contains(name));
        }

        if (!string.IsNullOrWhiteSpace(description))
        {
            query = query.Where(discipline => discipline.Description.Contains(description));
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(discipline => discipline.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(discipline => new DisciplineResponse
            {
                Id = discipline.Id,
                Name = discipline.Name,
                Description = discipline.Description
            })
            .ToListAsync();

        return new PagedResultResponse<DisciplineResponse>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }
}
