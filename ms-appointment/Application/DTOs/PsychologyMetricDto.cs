using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class PsychologyMetricDto
    {
        public int MoodScale { get; set; }
        public int AnxietyLevel { get; set; } 
        public PsychologyMetricEnums.TaskCompletion TaskCompletion { get; set; }
    }
}
