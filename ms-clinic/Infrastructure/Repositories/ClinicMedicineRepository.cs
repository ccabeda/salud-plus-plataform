using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ClinicMedicineRepository : IClinicMedicineRepository
{
    private readonly AppDbContext _context;

    public ClinicMedicineRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddClinicMedicineAsync(ClinicMedicine clinicMedicine, CancellationToken ct)
    {
        await _context.ClinicMedicines.AddAsync(clinicMedicine, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<bool> ExistsAsync(int clinicId, int medicineId, CancellationToken ct)
    {
        return await _context.ClinicMedicines
            .AsNoTracking()
            .AnyAsync(cm => cm.ClinicId == clinicId && cm.MedicineId == medicineId, ct);
    }

    public async Task<ClinicMedicine?> GetByIdsAsync(int clinicId, int medicineId, CancellationToken ct)
    {
        return await _context.ClinicMedicines
            .AsNoTracking()
            .Include(cm => cm.Medicine)
            .Include(cm => cm.Clinic)
            .FirstOrDefaultAsync(cm => cm.ClinicId == clinicId && cm.MedicineId == medicineId, ct);
    }

    public async Task<bool> DeleteExpiredMedicinesAsync(int clinicId, CancellationToken ct)
    {
        var today = DateTime.UtcNow;

        var expiredMedicines = await _context.ClinicMedicines
            .Where(cm => cm.ClinicId == clinicId && cm.ExpirationDate < today)
            .ToListAsync(ct);

        if (expiredMedicines.Count == 0)
        {
            return false;
        }

        _context.ClinicMedicines.RemoveRange(expiredMedicines);
        await _context.SaveChangesAsync(ct);

        return true;
    }

    public async Task<bool> DeleteClinicMedicineAsync(int id, CancellationToken ct)
    {
        var clinicMedicine = await _context.ClinicMedicines.FindAsync([id], ct);

        if (clinicMedicine is null)
        {
            return false;
        }

        _context.ClinicMedicines.Remove(clinicMedicine);
        await _context.SaveChangesAsync(ct);

        return true;
    }

    public async Task<List<ClinicMedicine>> GetExpiredMedicinesAsync(CancellationToken ct)
    {
        var today = DateTime.UtcNow;

        return await _context.ClinicMedicines
            .AsNoTracking()
            .Include(cm => cm.Clinic)
            .Include(cm => cm.Medicine)
            .Where(cm => cm.ExpirationDate < today)
            .ToListAsync(ct);
    }

    public async Task<List<ClinicMedicine>> GetNearExpirationMedicinesAsync(CancellationToken ct)
    {
        var today = DateTime.UtcNow.Date;
        var limitDate = today.AddDays(30);

        return await _context.ClinicMedicines
            .AsNoTracking()
            .Include(cm => cm.Clinic)
            .Include(cm => cm.Medicine)
            .Where(cm =>
                cm.ExpirationDate >= today &&
                cm.ExpirationDate <= limitDate)
            .OrderBy(cm => cm.Medicine.Name)
            .ToListAsync(ct);
    }

    public async Task<List<ClinicMedicine>> GetLowStockMedicinesAsync(CancellationToken ct)
    {
        return await _context.ClinicMedicines
            .AsNoTracking()
            .Include(cm => cm.Clinic)
            .Include(cm => cm.Medicine)
            .Where(cm => cm.Stock <= cm.MinStock)
            .OrderBy(cm => cm.Medicine.Name)
            .ToListAsync(ct);
    }
}
