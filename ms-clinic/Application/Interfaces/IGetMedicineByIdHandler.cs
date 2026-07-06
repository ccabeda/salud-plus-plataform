using Application.DTOs;

namespace Application.Interfaces;

public interface IGetMedicineByIdHandler
{
    Task<MedicineResponseDto> HandleAsync(int id, CancellationToken ct);
}
