using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class AgendaDto
    {
        public int Id { get; set; }
        public int ProfessionalId { get; set; }
        public string WeekDay { get; set; } = string.Empty;
        public TimeOnly StartHour { get; set; }
        public TimeOnly EndHour { get; set; }
    }
}
