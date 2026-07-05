using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IClinicRepository
    {
        Task AddAsync(Clinic clinic, CancellationToken ct = default);
        Task<IEnumerable<Clinic>> GetAllAsync(CancellationToken ct = default);
        Task<Clinic> GetByIdAsync(int id, CancellationToken ct = default);

        Task<Clinic?> GetByAdminIdAsync(int adminId, CancellationToken ct);

    }
}
