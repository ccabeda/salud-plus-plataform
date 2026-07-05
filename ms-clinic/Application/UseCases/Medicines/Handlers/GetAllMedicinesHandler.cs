using Application.DTOs;
using Application.Interfaces;

namespace Application.UseCases.Medicines.Handlers
{
    public class GetAllMedicinesHandler : IGetAllMedicinesHandler
    {
        private readonly IMedicineRepository _repository;

        public GetAllMedicinesHandler(IMedicineRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<MedicineResponseDto>> HandleAsync(CancellationToken ct = default)
        {
            var medicines = await _repository.GetAllAsync(ct);

            return medicines.Select(medicine => new MedicineResponseDto
            {
                Id = medicine.Id,
                Name = medicine.Name,
                Concentration = medicine.Concentration,
                Unit = medicine.Unit,
                Description = medicine.Description
            });
        }
    }
}
