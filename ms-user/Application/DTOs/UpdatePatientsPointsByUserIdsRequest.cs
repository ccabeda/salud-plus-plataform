using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class UpdatePatientsPointsByUserIdsRequest
    {
        public List<int> UserIds { get; set; } = new();
        public int Points { get; set; }
    }
}
