using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class AppointmentsOfWeek
    {
        public string DayName { get; set; } = string.Empty;
        public int DayNumber { get; set; }
        public List<AppointmentDetailedDto> Appointments { get; set; } = [];
    }
}
