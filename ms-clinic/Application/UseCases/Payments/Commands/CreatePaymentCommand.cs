using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Payments.Commands
{
    public class CreatePaymentCommand
    {
        public int PatientId { get; set; }
        public int ProfessionalId { get; set; }
        public int ClinicId { get; set; }
        public Guid AppointmentId { get; set; }

        public decimal AppointmentAmount { get; set; }

        public DateTime CreatedAt { get; set; }


    }
}
