using Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases._Appointment.Queries
{
    public class GetActiveAppointmentsByDisciplineQuery
    {
        public int? ProfessionalId { get; set; }
        public int? PatientId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public DateTime? StartAt { get; set; }
        public DateTime? EndAt { get; set; }
    }
}
