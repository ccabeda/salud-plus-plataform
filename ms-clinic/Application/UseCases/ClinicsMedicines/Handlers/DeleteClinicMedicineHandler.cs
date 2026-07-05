using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.ClinicsMedicines.Handlers
{
    public class DeleteClinicMedicineHandler :IDeleteClinicMedicineHandler
    {

        private readonly IClinicMedicineRepository _repository;

        public DeleteClinicMedicineHandler(IClinicMedicineRepository repository)
        {
            _repository = repository;
        }



        public async Task DeleteClinicMedicineHandleAsync(int id, CancellationToken ct)
        {
            var deleted = await _repository.DeleteClinicMedicineAsync(id, ct);
            if (!deleted)
                throw new KeyNotFoundException($"El registro de inventario con ID {id} no existe.");
        }


    }
}
