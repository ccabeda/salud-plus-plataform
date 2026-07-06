using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class MetricsToChartDto
    {
        public List<SessionDto> Sessions { get; set; } = [];
        public bool IsPatientWorseningAlert { get; set; } = false;
    }
}
