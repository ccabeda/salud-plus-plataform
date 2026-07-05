using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IMedicineRepository
    {
        
        Task<int> AddAsync(Medicine medicine, CancellationToken ct);

        
        Task<Medicine?> GetByIdAsync(int id, CancellationToken ct);

        Task<IReadOnlyList<Medicine>> GetAllAsync(CancellationToken ct);

    }
}
