using Domain.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class PsychologyMetric
    {
        public Guid Id { get; set; }
        public Guid SessionId { get; set; }

        [Range(1, 10, ErrorMessage = "La escala de animo debe ir de 1 a 10.")]
        public int MoodScale { get; set; }

        [Range(1, 10, ErrorMessage = "La escala de ansiedad debe ir de 1 a 10.")]
        public int AnxietyLevel { get; set; } // Escala 1-10
        public PsychologyMetricEnums.TaskCompletion TaskCompletion { get; set; }

        public Session Session { get; set; } = null!;
    }
}
