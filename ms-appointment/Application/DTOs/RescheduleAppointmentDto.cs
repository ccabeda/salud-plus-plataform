using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class RescheduleAppointmentDto
    {
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
    }
}
