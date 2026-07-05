using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class AlertPatientAbsenceDto
    {
        public int PatientId { get; set; }
        public int? UserId { get; set; }
        public string PatientFullName { get; set; }
        public string PatientEmail { get; set; }
        public DateTime LastAbsence { get; set; }
    }
}
