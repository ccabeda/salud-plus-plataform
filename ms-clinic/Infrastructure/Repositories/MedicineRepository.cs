using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class MedicineRepository : IMedicineRepository
    {

        private readonly AppDbContext _context;

        public MedicineRepository(AppDbContext context)
        {
            _context = context;
        }


        public async Task<int> AddAsync(Medicine medicine, CancellationToken ct)
        {
            await _context.Medicines.AddAsync(medicine, ct);
            await _context.SaveChangesAsync(ct);

            
            return medicine.Id;
        }

        public async Task<Medicine?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _context.Medicines
                .FirstOrDefaultAsync(m => m.Id == id, ct);
        }

        public async Task<IReadOnlyList<Medicine>> GetAllAsync(CancellationToken ct)
        {
            return await _context.Medicines
                .OrderBy(m => m.Name)
                .ToListAsync(ct);
        }














    }
}
