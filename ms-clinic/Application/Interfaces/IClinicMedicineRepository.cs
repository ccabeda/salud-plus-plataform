using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IClinicMedicineRepository
    {
        Task<ClinicMedicine?> GetByIdsAsync(int clinicId, int medicineId, CancellationToken ct);


        // Para el POST
        Task AddClinicMedicineAsync(ClinicMedicine clinicMedicine, CancellationToken ct);

        // Para validar si ya existe (para evitar conflictos 409)
        Task<bool> ExistsAsync(int clinicId, int medicineId, CancellationToken ct);

        Task<bool>DeleteExpiredMedicinesAsync(int clinicId, CancellationToken ct);

        // En IClinicMedicineRepository.cs
        Task<bool> DeleteClinicMedicineAsync(int id, CancellationToken ct);

        Task<List<ClinicMedicine>> GetExpiredMedicinesAsync(CancellationToken ct);

        Task<List<ClinicMedicine>> GetNearExpirationMedicinesAsync(CancellationToken ct);

        Task<List<ClinicMedicine>> GetLowStockMedicinesAsync(CancellationToken ct);

    }
}