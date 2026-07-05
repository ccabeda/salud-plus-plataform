using Application.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;

namespace Application.UseCases.Medicines.Handlers
{
    public class GetMedicineByIdHandler : IGetMedicineByIdHandler
    {
        private readonly IMedicineRepository _repository;

        public GetMedicineByIdHandler(IMedicineRepository repository)
        {
            _repository = repository;
        }


        public async Task<MedicineResponseDto> HandleAsync(int id, CancellationToken ct)
        {
            // 1. Buscamos en el repositorio
            var medicine = await _repository.GetByIdAsync(id, ct);

            // 2. Si no se encuentra, lanzamos la excepción que el controller capturará
            if (medicine == null)
                throw new KeyNotFoundException($"No se encontró una medicina con el ID {id}.");

            // 3. Mapeamos la entidad a DTO y lo retornamos
            return new MedicineResponseDto
            {
                Id = medicine.Id,
                Name = medicine.Name,
                Concentration = medicine.Concentration, 
                Unit = medicine.Unit,
                Description = medicine.Description
            };
        }



    }
}
