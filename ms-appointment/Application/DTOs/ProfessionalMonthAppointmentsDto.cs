using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class ProfessionalMonthAppointmentsDto
    {
        public Guid Id { get; set; }
        public int PatientId { get; set; }
        public int ProfessionalId { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public bool IsSpecialAppointment { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}
