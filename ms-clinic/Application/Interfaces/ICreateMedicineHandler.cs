using Application.DTOs;
using Application.UseCases.Medicines.Commands;

namespace Application.Interfaces;

public interface ICreateMedicineHandler
{
    Task<MedicineResponseDto> HandleAsync(CreateMedicineCommand command, CancellationToken ct);
}
