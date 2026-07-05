using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class PatientData
    {
        public int PatientId { get; set; }
        public string FullName { get; set; } = string.Empty;
    }
}
