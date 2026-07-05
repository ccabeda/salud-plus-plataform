using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Professionals.Queries
{
    public class GetProfessionalsDetailsByIdsQuery
    {
        public List<int> ProfessionalIds { get; set; } = new();
    }
}
