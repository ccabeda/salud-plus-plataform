using Domain.Entities;

namespace Application.Interfaces;

public interface IClinicMedicineRepository
{
    Task<ClinicMedicine?> GetByIdsAsync(int clinicId, int medicineId, CancellationToken ct);
    Task AddClinicMedicineAsync(ClinicMedicine clinicMedicine, CancellationToken ct);
    Task<bool> ExistsAsync(int clinicId, int medicineId, CancellationToken ct);
    Task<bool> DeleteExpiredMedicinesAsync(int clinicId, CancellationToken ct);
    Task<bool> DeleteClinicMedicineAsync(int id, CancellationToken ct);
    Task<List<ClinicMedicine>> GetExpiredMedicinesAsync(CancellationToken ct);
    Task<List<ClinicMedicine>> GetNearExpirationMedicinesAsync(CancellationToken ct);
    Task<List<ClinicMedicine>> GetLowStockMedicinesAsync(CancellationToken ct);
}
