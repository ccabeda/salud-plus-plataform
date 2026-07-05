using Application.DTOs;
using Application.UseCases.Patients.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IHandlers
{
    public interface IGetPatientsDetailsByIdsQueryHandler
    {
        Task<List<PatientDetailResponse>> Handle(GetPatientsDetailsByIdsQuery query);
    }
}
