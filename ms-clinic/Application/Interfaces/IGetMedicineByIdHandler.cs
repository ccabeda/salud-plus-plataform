using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;

namespace Application.Interfaces
{
    public interface IGetMedicineByIdHandler
    {
        Task<MedicineResponseDto> HandleAsync(int id, CancellationToken ct);

    }
}
