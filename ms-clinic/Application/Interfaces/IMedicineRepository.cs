using Domain.Entities;

namespace Application.Interfaces;

public interface IMedicineRepository
{
    Task<int> AddAsync(Medicine medicine, CancellationToken ct);
    Task<Medicine?> GetByIdAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<Medicine>> GetAllAsync(CancellationToken ct);
}
