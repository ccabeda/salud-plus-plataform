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

        public string PatientLevel { get; set; }
        public bool Free { get; set; }

        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public decimal FinalAmount { get; set; }


    }
}
