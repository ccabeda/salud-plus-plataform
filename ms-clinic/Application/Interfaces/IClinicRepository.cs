using Domain.Entities;

namespace Application.Interfaces;

public interface IClinicRepository
{
    Task AddAsync(Clinic clinic, CancellationToken ct = default);
    Task<IEnumerable<Clinic>> GetAllAsync(CancellationToken ct = default);
    Task<Clinic> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Clinic?> GetByAdminIdAsync(int adminId, CancellationToken ct);
    Task AddClinicAdminsAsync(int clinicId, IEnumerable<int> adminIds, CancellationToken ct);
    Task<IReadOnlyList<int>> GetAdminIdsByClinicIdAsync(int clinicId, CancellationToken ct);
}
