using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class AppointmentDetailedDto
    {
        public Guid AppointmentId { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public string Professional {  get; set; } = string.Empty;
        public string Patient {  get; set; } = string.Empty;
        public bool IsSpecialAppointment { get; set; } = false;
        public bool Asistence { get; set; }
    }
}
