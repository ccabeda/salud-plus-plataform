using Application.DTOs;

namespace Application.Interfaces
{
    public interface IGetAllMedicinesHandler
    {
        Task<IEnumerable<MedicineResponseDto>> HandleAsync(CancellationToken ct = default);
    }
}
