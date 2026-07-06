using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class KinesiologyMetricDto
    {
        public int PainScale { get; set; }
        public double RangeOfMotion { get; set; }
        public int MuscleStrength { get; set; }
        public KinesiologyMetricEnums.Gait Gait { get; set; }
        public KinesiologyMetricEnums.Edema Edema { get; set; }
        public KinesiologyMetricEnums.FunctionalTests FunctionalTest { get; set; }
        public string FunctionalTestResult { get; set; } = string.Empty;
    }
}
