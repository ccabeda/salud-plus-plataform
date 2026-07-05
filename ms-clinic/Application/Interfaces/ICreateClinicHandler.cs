using Application.UseCases.Clinics.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface ICreateClinicHandler
    {
        Task<int> HandleAsync(CreateClinicCommand command, CancellationToken ct = default);



    }
}
