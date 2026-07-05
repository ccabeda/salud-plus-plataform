using Application.UseCases.ClinicsMedicines.Queries;
using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IGetMedicineStockHandler
    {
        Task<MedicineStockResponseDto> HandleAsync(GetMedicineStockQuery query, CancellationToken ct);


    }
}
