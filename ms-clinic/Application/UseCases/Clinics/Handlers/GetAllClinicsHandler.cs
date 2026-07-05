using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Application.UseCases.Clinics.Queries;

namespace Application.UseCases.Clinics.Handlers
{
    public class GetAllClinicsHandler : IGetAllClinicsHandler
    {

        private readonly IClinicRepository _clinicRepository;

        public GetAllClinicsHandler(IClinicRepository clinicRepository)
        {
            _clinicRepository = clinicRepository;
        }


        public async Task<IEnumerable<Clinic>> HandleAsync(GetAllClinicsQuery query, CancellationToken ct = default)
        {
            
            return await _clinicRepository.GetAllAsync(ct);
        }




    }
}
