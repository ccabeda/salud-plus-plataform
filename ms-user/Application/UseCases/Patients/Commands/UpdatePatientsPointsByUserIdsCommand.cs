using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Patients.Commands
{
    public class UpdatePatientsPointsByUserIdsCommand
    {
        public List<int> UserIds { get; set; } = new();
        public int Points { get; set; }
    }
}
