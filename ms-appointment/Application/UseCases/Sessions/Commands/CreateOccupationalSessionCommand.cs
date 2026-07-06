using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Sessions.Commands
{
    public class CreateOccupationalSessionCommand : CreateSessionCommand
    {
        [Range(1, 10, ErrorMessage = "La independencia debe ir de 1 a 10.")]
        public int IndependenceScale { get; set; }
        public OccupationalTherapyMetricEnums.MotorSkills FineMotorSkills { get; set; }
        public OccupationalTherapyMetricEnums.MotorSkills GrossMotorSkills { get; set; }
        public OccupationalTherapyMetricEnums.Orientation Orientation { get; set; }
        public OccupationalTherapyMetricEnums.CognitiveProcess Attention { get; set; }
        public OccupationalTherapyMetricEnums.CognitiveProcess Memory { get; set; }
    }
}