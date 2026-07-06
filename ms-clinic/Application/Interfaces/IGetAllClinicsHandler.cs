using Application.UseCases.Clinics.Queries;
using Domain.Entities;

namespace Application.Interfaces;

public interface IGetAllClinicsHandler
{
    Task<IEnumerable<Clinic>> HandleAsync(GetAllClinicsQuery query, CancellationToken ct = default);
}
