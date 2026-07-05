using Application.UseCases.Clinics.Queries;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IGetAllClinicsHandler
    {
        Task<IEnumerable<Clinic>> HandleAsync(GetAllClinicsQuery query, CancellationToken ct = default);
    }
}
