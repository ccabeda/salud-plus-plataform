using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class OccupationalMetricDto
    {
        public int IndependenceScale { get; set; } 
        public OccupationalTherapyMetricEnums.MotorSkills FineMotorSkills { get; set; }
        public OccupationalTherapyMetricEnums.MotorSkills GrossMotorSkills { get; set; }
        public OccupationalTherapyMetricEnums.Orientation Orientation { get; set; }
        public OccupationalTherapyMetricEnums.CognitiveProcess Attention { get; set; }
        public OccupationalTherapyMetricEnums.CognitiveProcess Memory { get; set; }
    }
}
