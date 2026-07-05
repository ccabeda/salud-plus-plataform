using Application.DTOs;
using Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases._Appointment.Commands
{
    public class CreateAppointmentCommand
    {
        public int PatientId { get; set; }
        public int ProfessionalId { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
    }
}
