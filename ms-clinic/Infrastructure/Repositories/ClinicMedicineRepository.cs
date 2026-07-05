using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ClinicMedicineRepository : IClinicMedicineRepository
    {
        private readonly AppDbContext _context;

        public ClinicMedicineRepository(AppDbContext context)
        {
            _context = context;
        }




        //metodos

        public async Task AddClinicMedicineAsync(ClinicMedicine clinicMedicine, CancellationToken ct)
        {
            await _context.ClinicMedicines.AddAsync(clinicMedicine, ct);
            await _context.SaveChangesAsync(ct);
        }


        public async Task<bool> ExistsAsync(int clinicId, int medicineId, CancellationToken ct)
        {
            return await _context.ClinicMedicines
                .AnyAsync(cm => cm.ClinicId == clinicId && cm.MedicineId == medicineId, ct);
        }


        public async Task<ClinicMedicine?> GetByIdsAsync(int clinicId, int medicineId, CancellationToken ct)
        {
            return await _context.ClinicMedicines
                .Include(cm => cm.Medicine)
                .Include(cm => cm.Clinic)
                .FirstOrDefaultAsync(cm => cm.ClinicId == clinicId && cm.MedicineId == medicineId, ct);
        }


        public async Task<bool> DeleteExpiredMedicinesAsync(int clinicId, CancellationToken ct)
        {
            var today = DateTime.UtcNow;

            // Buscamos los registros que cumplen la condición de vencidos
            var expiredMedicines = await _context.ClinicMedicines
                .Where(cm => cm.ClinicId == clinicId && cm.ExpirationDate < today)
                .ToListAsync(ct);

            if (!expiredMedicines.Any())
            {
                return false;
            }

            _context.ClinicMedicines.RemoveRange(expiredMedicines);
            await _context.SaveChangesAsync(ct);

            return true;
        }

        public async Task<bool> DeleteClinicMedicineAsync(int id, CancellationToken ct)
        {
            var ClinicMedicine = await _context.ClinicMedicines.FindAsync(new object[] { id }, ct);

            if (ClinicMedicine == null)
                return false;

            _context.ClinicMedicines.Remove(ClinicMedicine);
            await _context.SaveChangesAsync(ct);
            return true;
        }


        public async Task<List<ClinicMedicine>> GetExpiredMedicinesAsync(CancellationToken ct)
        {
            var today = DateTime.UtcNow;

            return await _context.ClinicMedicines
                .Include(cm => cm.Clinic)
                .Include(cm => cm.Medicine)
                .Where(cm => cm.ExpirationDate < today)
                .ToListAsync(ct);
        }



        public async Task<List<ClinicMedicine>> GetNearExpirationMedicinesAsync( CancellationToken ct)
        {
            var today = DateTime.Today;
            var limitDate = today.AddDays(30);

            return await _context.ClinicMedicines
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
                .Include(cm => cm.Clinic)
                .Include(cm => cm.Medicine)
                .Where(cm => cm.Stock <= cm.MinStock)
                .OrderBy(cm => cm.Medicine.Name)
                .ToListAsync(ct);
        }

    }
}
