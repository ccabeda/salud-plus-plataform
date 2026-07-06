using Application.UseCases.Clinics.Commands;

namespace Application.Interfaces;

public interface ICreateClinicHandler
{
    Task<int> HandleAsync(CreateClinicCommand command, CancellationToken ct = default);
}
