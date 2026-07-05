using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;
using Application.UseCases.Medicines.Commands;

namespace Application.Interfaces
{
    public interface ICreateMedicineHandler
    {
        Task<MedicineResponseDto> CreateMedicineAsync(CreateMedicineCommand command, CancellationToken ct);

    }
}
