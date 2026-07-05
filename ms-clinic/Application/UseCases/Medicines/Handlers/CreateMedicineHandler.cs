using Application.DTOs;
using Application.Interfaces;
using Application.UseCases.Medicines.Commands;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Medicines.Handlers
{
    
    
        public class CreateMedicineHandler : ICreateMedicineHandler
        {
            private readonly IMedicineRepository _repository;

            public CreateMedicineHandler(IMedicineRepository repository)
            {
                _repository = repository;
            }

            public async Task<MedicineResponseDto> CreateMedicineAsync(CreateMedicineCommand command, CancellationToken ct)
            {
                // 1. Validaciones
                if (string.IsNullOrWhiteSpace(command.Name))
                    throw new ArgumentException("El nombre de la medicina es obligatorio.");

            if (command.Concentration <= 0)
                throw new ArgumentException("La concentración debe ser mayor a 0.");

            // 2. Mapeo a entidad
            var medicine = new Medicine
                {
                    Name = command.Name,
                    Concentration = command.Concentration,
                    Unit = command.Unit,
                    Description = command.Description,
                    
                };

                // 3. Guardado
                var id = await _repository.AddAsync(medicine, ct);

                // 4. Retornamos el DTO 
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
}
