using Application.Interfaces.IRepository.IQuery;
using Application.DTOs;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Query;

public class RepositorySpecialityQuery : IRepositorySpecialityQuery
{
    private readonly ApplicationDbContext _context;

    public RepositorySpecialityQuery(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Exists(int id)
    {
        return await _context.Specialities
            .AsNoTracking()
            .AnyAsync(speciality => speciality.Id == id);
    }

    public async Task<Speciality?> GetById(int id)
    {
        var speciality = await _context.Specialities.FindAsync(id);
        return speciality;
    }

    public async Task<bool> HasProfessionals(int id)
    {
        return await _context.Professionals
            .AsNoTracking()
            .AnyAsync(professional => professional.SpecialityId == id);
    }

    public async Task<PagedResultResponse<SpecialityResponse>> GetSpecialities(string? name, string? description, int? disciplineId, int page, int pageSize)
    {
        var query = _context.Specialities
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(name))
        {
            query = query.Where(speciality => speciality.Name.Contains(name));
        }

        if (!string.IsNullOrWhiteSpace(description))
        {
            query = query.Where(speciality => speciality.Description.Contains(description));
        }

        if (disciplineId.HasValue)
        {
            query = query.Where(speciality => speciality.DisciplineId == disciplineId.Value);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(speciality => speciality.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(speciality => new SpecialityResponse
            {
                Id = speciality.Id,
                DisciplineId = speciality.DisciplineId,
                Name = speciality.Name,
                Description = speciality.Description,
                Price = speciality.Price
            })
            .ToListAsync();

        return new PagedResultResponse<SpecialityResponse>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }
}
