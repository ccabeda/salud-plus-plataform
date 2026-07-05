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
    public class ClinicRepository : IClinicRepository
    {
        private readonly AppDbContext _context;

        public ClinicRepository(AppDbContext context)
        {
            _context = context;
        }

        //metodo para agregar una clinica
        public async Task AddAsync(Clinic clinic, CancellationToken ct = default)
        {
            
            await _context.Clinics.AddAsync(clinic, ct);
            await _context.SaveChangesAsync(ct);
        }

        //metodo que devuelve todas las clinicas
        public async Task<IEnumerable<Clinic>> GetAllAsync(CancellationToken ct = default)
        {
            
            return await _context.Clinics.ToListAsync(ct);
        }


        //metodo para buscar una clinica en especifica
        public async Task<Clinic> GetByIdAsync(int id, CancellationToken ct = default)
        {
            // 1. Buscamos en la base de datos
            var clinic = await _context.Clinics.FirstOrDefaultAsync(c => c.Id == id, ct);

            // 2. Si es nulo, tiramos la excepción 
            if (clinic == null)
            {
                
                throw new KeyNotFoundException($"No se encontró la clínica con el ID {id} en la base de datos.");
            }

            
            return clinic;
        }

        public async Task<Clinic?> GetByAdminIdAsync(int adminId, CancellationToken ct)
        {
            return await _context.Clinics
                .FirstOrDefaultAsync(c => c.AdminId == adminId, ct);
        }
    }
}
