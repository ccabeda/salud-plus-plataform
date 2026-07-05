using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class AppointmentDto
    {
        public Guid Id { get; set; }
        public int PatientId { get; set; }
        public int ProfessionalId { get; set; }
        public Guid SessionId { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public bool Asistence { get; set; } = false;
        public string PatientLevel { get; set; } = string.Empty;
        public bool Free { get; set; } = false;
    }
}
