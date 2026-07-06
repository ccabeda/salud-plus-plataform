using Application.DTOs;
using Application.Interfaces;
using Application.UseCases.Medicines.Commands;
using Domain.Entities;

namespace Application.UseCases.Medicines.Handlers;

public class CreateMedicineHandler : ICreateMedicineHandler
{
    private readonly IMedicineRepository _repository;

    public CreateMedicineHandler(IMedicineRepository repository)
    {
        _repository = repository;
    }

    public async Task<MedicineResponseDto> HandleAsync(CreateMedicineCommand command, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(command.Name))
        {
            throw new ArgumentException("El nombre de la medicina es obligatorio.");
        }

        if (command.Concentration <= 0)
        {
            throw new ArgumentException("La concentración debe ser mayor a 0.");
        }

        var medicine = new Medicine
        {
            Name = command.Name,
            Concentration = command.Concentration,
            Unit = command.Unit,
            Description = command.Description
        };

        var id = await _repository.AddAsync(medicine, ct);

        return new MedicineResponseDto
        {
            Id = id,
            Name = medicine.Name,
            Concentration = medicine.Concentration,
            Unit = medicine.Unit,
            Description = medicine.Description
        };
    }
}
