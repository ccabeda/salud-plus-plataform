using Application.DTOs;
using Application.Interfaces.IRepository.IQuery;
using Domain.Constants;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Query;

public class RepositoryUserQuery : IRepositoryUserQuery
{
    private readonly ApplicationDbContext _context;

    public RepositoryUserQuery(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetById(int id)
    {
        return await _context.Users
            .AsNoTracking()
            .Include(user => user.Patient)
            .Include(user => user.Professional)
            .FirstOrDefaultAsync(user => user.Id == id);
    }

    public async Task<string?> GetRoleByUserId(int userId)
    {
        return await _context.UserRoles
            .AsNoTracking()
            .Where(userRole => userRole.UserId == userId)
            .Join(
                _context.Roles.AsNoTracking(),
                userRole => userRole.RoleId,
                role => role.Id,
                (_, role) => role.Name)
            .FirstOrDefaultAsync();
    }

    public async Task<PagedResultResponse<UserListItemResponse>> GetUsers(string? name, string? email, string? role, int? specialityId, int? clinicId, bool includeServiceAccounts, int page, int pageSize)
    {
        var query = _context.Users
            .AsNoTracking()
            .AsQueryable();

        if (clinicId is not null)
        {
            query = query.Where(user => user.ClinicId == clinicId.Value);
        }

        if (!string.IsNullOrWhiteSpace(name))
        {
            query = query.Where(user =>
                user.Name.Contains(name) ||
                user.Surname.Contains(name));
        }

        if (!string.IsNullOrWhiteSpace(email))
        {
            query = query.Where(user => user.Email != null && user.Email.Contains(email));
        }

        if (!string.IsNullOrWhiteSpace(role))
        {
            query =
                from user in query
                join userRole in _context.UserRoles.AsNoTracking() on user.Id equals userRole.UserId
                join identityRole in _context.Roles.AsNoTracking() on userRole.RoleId equals identityRole.Id
                where identityRole.Name == role
                select user;
        }
        else if (!includeServiceAccounts)
        {
            query = query.Where(user =>
                !_context.UserRoles.AsNoTracking()
                    .Join(
                        _context.Roles.AsNoTracking(),
                        userRole => userRole.RoleId,
                        identityRole => identityRole.Id,
                        (userRole, identityRole) => new { userRole.UserId, identityRole.Name })
                    .Any(userRole => userRole.UserId == user.Id
                        && (userRole.Name == UserRoles.ClinicService || userRole.Name == UserRoles.ClinicWorker)));
        }

        if (specialityId is not null)
        {
            query =
                from user in query
                join professional in _context.Professionals.AsNoTracking() on user.Id equals professional.UserId
                where professional.SpecialityId == specialityId.Value
                select user;
        }

        var totalCount = await query.CountAsync();

        var items = await (
                from user in query
                join userRole in _context.UserRoles.AsNoTracking() on user.Id equals userRole.UserId
                join identityRole in _context.Roles.AsNoTracking() on userRole.RoleId equals identityRole.Id
                join patient in _context.Patients.AsNoTracking() on user.Id equals patient.UserId into patientGroup
                from patient in patientGroup.DefaultIfEmpty()
                join professional in _context.Professionals.AsNoTracking() on user.Id equals professional.UserId into professionalGroup
                from professional in professionalGroup.DefaultIfEmpty()
                orderby user.Id
                select new UserListItemResponse
                {
                    Id = user.Id,
                    PatientId = patient != null ? patient.Id : null,
                    ClinicId = user.ClinicId,
                    Email = user.Email ?? string.Empty,
                    Name = user.Name,
                    Surname = user.Surname,
                    PhoneNumber = user.PhoneNumber,
                    Role = identityRole.Name ?? string.Empty,
                    SpecialityId = professional != null ? professional.SpecialityId : null,
                    Licence = professional != null ? professional.Licence : null
                })
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResultResponse<UserListItemResponse>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<List<User>> GetSecretariesByClinicId(int clinicId, CancellationToken ct)
    {
        return await (from user in _context.Users
                      join userRole in _context.UserRoles.AsNoTracking() on user.Id equals userRole.UserId
                      join role in _context.Roles.AsNoTracking() on userRole.RoleId equals role.Id
                      where role.Name == UserRoles.Secretary && user.ClinicId == clinicId
                      select user)
                      .ToListAsync(ct);
    }
}
