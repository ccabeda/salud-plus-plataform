using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class ProfessionalDetailedData
    {
        public int ProfessionalId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string SpecialityName { get; set; } = string.Empty;
        public string DisciplineName { get; set; } = string.Empty;

    }
}
