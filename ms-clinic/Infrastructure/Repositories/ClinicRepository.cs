using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ClinicRepository : IClinicRepository
{
    private readonly AppDbContext _context;

    public ClinicRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Clinic clinic, CancellationToken ct = default)
    {
        await _context.Clinics.AddAsync(clinic, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<IEnumerable<Clinic>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.Clinics
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task<Clinic> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.Clinics
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, ct)
            ?? throw new KeyNotFoundException($"No se encontró la clínica con el ID {id} en la base de datos.");
    }

    public async Task<Clinic?> GetByAdminIdAsync(int adminId, CancellationToken ct)
    {
        return await _context.ClinicAdmins
            .AsNoTracking()
            .Where(ca => ca.AdminId == adminId)
            .Select(ca => ca.Clinic)
            .FirstOrDefaultAsync(ct);
    }

    public async Task AddClinicAdminsAsync(int clinicId, IEnumerable<int> adminIds, CancellationToken ct)
    {
        var distinctAdminIds = adminIds
            .Where(adminId => adminId > 0)
            .Distinct()
            .ToList();

        if (distinctAdminIds.Count == 0)
        {
            return;
        }

        var existingAdminIds = await _context.ClinicAdmins
            .Where(ca => ca.ClinicId == clinicId && distinctAdminIds.Contains(ca.AdminId))
            .Select(ca => ca.AdminId)
            .ToListAsync(ct);

        var newClinicAdmins = distinctAdminIds
            .Except(existingAdminIds)
            .Select(adminId => new ClinicAdmin
            {
                ClinicId = clinicId,
                AdminId = adminId
            });

        await _context.ClinicAdmins.AddRangeAsync(newClinicAdmins, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<int>> GetAdminIdsByClinicIdAsync(int clinicId, CancellationToken ct)
    {
        return await _context.ClinicAdmins
            .AsNoTracking()
            .Where(ca => ca.ClinicId == clinicId)
            .Select(ca => ca.AdminId)
            .ToListAsync(ct);
    }
}
