using Application.Interfaces;
using Application.UseCases.Clinics.Queries;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Clinics.Handlers
{
    public class GetClinicByIdHandler:IGetClinicByIdHandler
    {

        private readonly IClinicRepository _clinicRepository;

        public GetClinicByIdHandler(IClinicRepository clinicRepository)
        {
            _clinicRepository = clinicRepository;
        }


        public async Task<Clinic> HandleAsync(GetClinicByIdQuery query, CancellationToken ct = default)
        {
            

            return await _clinicRepository.GetByIdAsync(query.Id, ct);
        }




    }
}
