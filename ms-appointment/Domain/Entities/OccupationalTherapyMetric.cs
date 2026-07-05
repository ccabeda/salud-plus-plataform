using Domain.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class OccupationalTherapyMetric
    {
        public Guid Id { get; set; }
        public Guid SessionId { get; set; }

        [Range(1, 10, ErrorMessage = "La independencia debe ir de 1 a 10.")]
        public int IndependenceScale { get; set; } // Escala 1-10
        public OccupationalTherapyMetricEnums.MotorSkills FineMotorSkills { get; set; }
        public OccupationalTherapyMetricEnums.MotorSkills GrossMotorSkills { get; set; } 
        public OccupationalTherapyMetricEnums.Orientation Orientation { get; set; }
        public OccupationalTherapyMetricEnums.CognitiveProcess Attention { get; set; }
        public OccupationalTherapyMetricEnums.CognitiveProcess Memory { get; set; }

        public Session Session { get; set; } = null!;
    }
}
