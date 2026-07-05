using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Appointment
    {
        public Guid Id { get; set; }
        public int PatientId { get; set; }
        public int ProfessionalId { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public bool Asistence { get; set; } = false;
        public string PatientLevel { get; set; } = string.Empty;
        public bool Free { get; set; } = false;
        public bool IsPaid { get; set; } = false;
        public DateTime? PaidAt { get; set; }
        public bool IsSpecialAppointment { get; set; } = false;
        public string Reason { get; set; } = string.Empty;
        public bool Checked { get; set; } = false; 
        public Session Session { get; set; } = null!;
    }
}
