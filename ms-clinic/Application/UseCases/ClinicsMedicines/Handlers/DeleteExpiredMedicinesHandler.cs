using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces;

namespace Application.UseCases.ClinicsMedicines.Handlers
{
    public class DeleteExpiredMedicinesHandler : IDeleteExpiredMedicinesHandler
    {

        private readonly IClinicMedicineRepository _repository;

        public DeleteExpiredMedicinesHandler(IClinicMedicineRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> DeleteExpiredMedHandleAsync(int clinicId, CancellationToken ct)
        {
            
           return await _repository.DeleteExpiredMedicinesAsync(clinicId, ct);
        }






    }
}
