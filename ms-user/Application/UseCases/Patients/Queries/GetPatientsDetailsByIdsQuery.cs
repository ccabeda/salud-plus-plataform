using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Patients.Queries
{
    public class GetPatientsDetailsByIdsQuery
    {
        public List<int> PatientIds { get; set; } = new();
    }
}
