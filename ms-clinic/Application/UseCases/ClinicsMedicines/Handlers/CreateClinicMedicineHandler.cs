using Application.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.UseCases.ClinicsMedicines.Commands;

namespace Application.UseCases.ClinicsMedicines
{
    public class CreateClinicMedicineHandler : ICreateClinicMedicineHandler
    {

        private readonly IClinicMedicineRepository _repository;

        public CreateClinicMedicineHandler(IClinicMedicineRepository repository)
        {
            _repository = repository;
        }



        public async Task CreateClinicMedicineAsync(CreateClinicMedicineCommand command, CancellationToken ct)
        {
            // 1. Validaciones de negocio
            if (command.Stock < 0)
                throw new ArgumentException("El stock no puede ser negativo.");


            // 2. Mapeo del Comando a la Entidad
            var newClinicMedicine = new ClinicMedicine
            {
                ClinicId = command.ClinicId,
                MedicineId = command.MedicineId,
                Stock = command.Stock,
                Price = command.Price,
                MinStock = command.MinStock,
                ExpirationDate = command.ExpirationDate
            };

            // 3. Guardado
            await _repository.AddClinicMedicineAsync(newClinicMedicine, ct);
        }
        


    }
}
