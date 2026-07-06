using Application.UseCases.Clinics.Queries;
using Domain.Entities;

namespace Application.Interfaces;

public interface IGetClinicByIdHandler
{
    Task<Clinic> HandleAsync(GetClinicByIdQuery query, CancellationToken ct = default);
}
