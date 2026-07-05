using Application.DTOs;
using Application.Interfaces;
using Application.UseCases.ClinicsMedicines.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Application.UseCases.ClinicsMedicines.Handlers
{
    public class GetMedicineStockHandler : IGetMedicineStockHandler
    {
        private readonly IClinicMedicineRepository _repository;

        public GetMedicineStockHandler(IClinicMedicineRepository repository)
        {
            _repository = repository;
        }


        public async Task<MedicineStockResponseDto> HandleAsync(GetMedicineStockQuery query, CancellationToken ct)
        {
            // Validamos que los IDs tengan sentido
            if (query.ClinicId <= 0 || query.MedicineId <= 0)
            {
                throw new ArgumentException("Los IDs provistos no son válidos.");
            }

           

            // Buscamos en la tabla intermedia incluyendo los datos del medicamento y de la clínica

            var inventory = await _repository.GetByIdsAsync(query.ClinicId, query.MedicineId, ct);


            // Si no existe el registro de ese medicamento en esa clínica, disparamos el 404
            // Mantenemos el mensaje genérico para proteger la estructura de nuestra BD
            if (inventory == null)
            {
                throw new KeyNotFoundException("El medicamento no existe en esta clínica.");
            }

            if (inventory.Stock <= 0)
            {
                throw new InvalidOperationException("Actualmente no hay stock disponible de este medicamento.");
            }

            if (inventory.ExpirationDate < DateTime.Today)
            {
                
                throw new InvalidOperationException("El lote de este medicamento ha vencido, por lo tanto no se encuentra disponible.");
            }






            // Mapeamos la entidad de la Base de Datos a nuestro DTO de salida limpio
            var response = new MedicineStockResponseDto
            {
                MedicineId = inventory.MedicineId,
                MedicineName = inventory.Medicine.Name, // Nombre real (ej: Paracetamol)
                ClinicName = inventory.Clinic.Name,     // Nombre de la sucursal
                Stock = inventory.Stock,
                Price = inventory.Price,
                ExpirationDate = inventory.ExpirationDate

            };

            return response;
        }


    }
}
