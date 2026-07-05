using Application.UseCases.ClinicsMedicines.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface ICreateClinicMedicineHandler
    {
        Task CreateClinicMedicineAsync(CreateClinicMedicineCommand command, CancellationToken ct);
    }
}
