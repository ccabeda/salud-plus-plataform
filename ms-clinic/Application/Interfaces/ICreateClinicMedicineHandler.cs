using Application.UseCases.ClinicsMedicines.Commands;

namespace Application.Interfaces;

public interface ICreateClinicMedicineHandler
{
    Task HandleAsync(CreateClinicMedicineCommand command, CancellationToken ct);
}
