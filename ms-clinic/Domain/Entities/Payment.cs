using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Payment
    {
        public int Id { get; set; }

        // Relaciones
        public int PatientId { get; set; }
        public int ProfessionalId { get; set; }
        public int ClinicId { get; set; }
        public Guid AppointmentId { get; set; }

        // Info del pago
        public DateTime CreatedAt { get; set; }

        public decimal AppointmentAmount { get; set; }

        public decimal PaidAmount { get; set; }

        public decimal Discount { get; set; }

        public Clinic Clinic { get; set; } = null!;
    }
}
