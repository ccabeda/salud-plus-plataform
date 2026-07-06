using Application.DTOs;
using Application.UseCases.ClinicsMedicines.Queries;

namespace Application.Interfaces;

public interface IGetMedicineStockHandler
{
    Task<MedicineStockResponseDto> HandleAsync(GetMedicineStockQuery query, CancellationToken ct);
}
