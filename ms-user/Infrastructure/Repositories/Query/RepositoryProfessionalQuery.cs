using Application.DTOs;
using Application.Interfaces.IRepository.IQuery;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Query;

public class RepositoryProfessionalQuery : IRepositoryProfessionalQuery
{
    private readonly ApplicationDbContext _context;

    public RepositoryProfessionalQuery(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ProfessionalDetailResponse?> GetById(int id)
    {
        return await _context.Professionals
            .AsNoTracking()
            .Where(professional => professional.Id == id)
            .Select(professional => new ProfessionalDetailResponse
            {
                ProfessionalId = professional.Id,
                UserId = professional.UserId,
                ClinicId = professional.User.ClinicId,
                Email = professional.User.Email ?? string.Empty,
                Name = professional.User.Name,
                Surname = professional.User.Surname,
                PhoneNumber = professional.User.PhoneNumber,
                SpecialityId = professional.SpecialityId,
                SpecialityName = professional.Speciality.Name,
                DisciplineId = professional.Speciality.DisciplineId,
                DisciplineName = professional.Speciality.Discipline.Name,
                Licence = professional.Licence
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<ProfessionalByDisciplineResponse>> GetByDiscipline(int disciplineId, int? clinicId)
    {
        var query = _context.Professionals
            .AsNoTracking()
            .Where(professional => professional.Speciality.DisciplineId == disciplineId);

        if (clinicId is not null)
        {
            query = query.Where(professional => professional.User.ClinicId == clinicId.Value);
        }

        return await query
            .OrderBy(professional => professional.Id)
            .Select(professional => new ProfessionalByDisciplineResponse
            {
                ProfessionalId = professional.Id,
                UserId = professional.UserId
            })
            .ToListAsync();
    }

    public async Task<List<ProfessionalDetailResponse>> GetByIds(List<int> ids)
    {
        return await _context.Professionals
        .AsNoTracking()
        .Where(professional => ids.Contains(professional.Id))
        .Select(professional => new ProfessionalDetailResponse
        {
            ProfessionalId = professional.Id,
            UserId = professional.UserId,
            ClinicId = professional.User.ClinicId,
            Email = professional.User.Email ?? string.Empty,
            Name = professional.User.Name,
            Surname = professional.User.Surname,
            PhoneNumber = professional.User.PhoneNumber,
            SpecialityId = professional.SpecialityId,
            SpecialityName = professional.Speciality.Name,
            DisciplineId = professional.Speciality.DisciplineId,
            DisciplineName = professional.Speciality.Discipline.Name,
            Licence = professional.Licence
        })
        .ToListAsync();
    }
}
