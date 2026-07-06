using Application.Interfaces;
using Application.UseCases.ClinicsMedicines.Commands;
using Domain.Entities;

namespace Application.UseCases.ClinicsMedicines;

public class CreateClinicMedicineHandler : ICreateClinicMedicineHandler
{
    private readonly IClinicMedicineRepository _repository;

    public CreateClinicMedicineHandler(IClinicMedicineRepository repository)
    {
        _repository = repository;
    }

    public async Task HandleAsync(CreateClinicMedicineCommand command, CancellationToken ct)
    {
        if (command.Stock < 0)
        {
            throw new ArgumentException("El stock no puede ser negativo.");
        }

        var clinicMedicine = new ClinicMedicine
        {
            ClinicId = command.ClinicId,
            MedicineId = command.MedicineId,
            Stock = command.Stock,
            Price = command.Price,
            MinStock = command.MinStock,
            ExpirationDate = command.ExpirationDate
        };

        await _repository.AddClinicMedicineAsync(clinicMedicine, ct);
    }
}
