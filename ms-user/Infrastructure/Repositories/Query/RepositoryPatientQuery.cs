using Application.DTOs;
using Application.Interfaces.IRepository.IQuery;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Query;

public class RepositoryPatientQuery : IRepositoryPatientQuery
{
    private readonly ApplicationDbContext _context;

    public RepositoryPatientQuery(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PatientDetailResponse?> GetById(int id)
    {
        return await _context.Patients
            .AsNoTracking()
            .Where(patient => patient.Id == id)
            .Select(patient => new PatientDetailResponse
            {
                Id = patient.Id,
                UserId = patient.UserId,
                ClinicId = patient.User.ClinicId,
                Email = patient.User.Email ?? string.Empty,
                Name = patient.User.Name,
                Surname = patient.User.Surname,
                PhoneNumber = patient.User.PhoneNumber,
                BirthDate = patient.BirthDate,
                HealthInsurance = patient.HealthInsurance,
                Points = patient.Points,
                Level = patient.Level
            })
            .FirstOrDefaultAsync();
    }

    public async Task<Patient?> GetEntityById(int id)
    {
        return await _context.Patients
            .Include(patient => patient.User)
            .FirstOrDefaultAsync(patient => patient.Id == id);
    }

    public async Task<Patient?> GetEntityByUserId(int userId)
    {
        return await _context.Patients.FirstOrDefaultAsync(patient => patient.UserId == userId);
    }

    public async Task<List<PatientDetailResponse>> GetAllClinicPatients(int id)
    {
        var _clinicId = await _context.Users
            .AsNoTracking()
            .Where(user => user.Id == id)
            .Select(user => user.ClinicId)
            .FirstOrDefaultAsync();

        return await _context.Patients
            .AsNoTracking()
            .Where(patient => patient.User.ClinicId == _clinicId)
            
            .Select(patient => new PatientDetailResponse
            {
                Id = patient.Id,
                UserId = patient.UserId,
                ClinicId = patient.User.ClinicId,
                Email = patient.User.Email ?? string.Empty,
                Name = patient.User.Name,
                Surname = patient.User.Surname,
                PhoneNumber = patient.User.PhoneNumber,
                BirthDate = patient.BirthDate,
                HealthInsurance = patient.HealthInsurance,
                Points = patient.Points,
                Level = patient.Level
            })
            .ToListAsync();

    }

    public async Task<List<PatientDetailResponse>> GetByIds(List<int> ids)
    {
        return await _context.Patients
        .AsNoTracking()
        .Where(patient => ids.Contains(patient.Id))
        .Select(patient => new PatientDetailResponse
        {
            Id = patient.Id,
            UserId = patient.UserId,
            ClinicId = patient.User.ClinicId,
            Email = patient.User.Email ?? string.Empty,
            Name = patient.User.Name,
            Surname = patient.User.Surname,
            PhoneNumber = patient.User.PhoneNumber,
            BirthDate = patient.BirthDate,
            HealthInsurance = patient.HealthInsurance,
            Points = patient.Points,
            Level = patient.Level
        })
        .ToListAsync();
    }

    public async Task<List<Patient>> GetEntitiesByUserIds(List<int> userIds)
    {
        return await _context.Patients
        .Include(patient => patient.User)
        .Where(patient => userIds.Contains(patient.UserId))
        .ToListAsync();
    }
}
