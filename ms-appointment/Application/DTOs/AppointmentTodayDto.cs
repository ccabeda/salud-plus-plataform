using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.DTOs
{
    public class AppointmentTodayDto
    {
        public Guid AppointmentId { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public int PatientId { get; set; }
        public string Patient { get; set; } = string.Empty;
        public bool Asistence { get; set; }
        public Session? Session { get; set; }
    }
}
