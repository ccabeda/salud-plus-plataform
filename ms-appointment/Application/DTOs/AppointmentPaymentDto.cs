using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class AppointmentPaymentDto
    {
        public Guid AppointmentId { get; set; }
        public int PatientId { get; set; }
        public int ProfessionalId { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public decimal Price { get; set; }
        public string PatientLevel { get; set; } = string.Empty;
        public bool IsFree { get; set; }
        public int Discount { get; set; }
    }
}
