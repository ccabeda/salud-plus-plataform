
using Domain.Enum;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class KinesiologyMetric
    {
        public Guid Id { get; set; }
        public Guid SessionId { get; set; }

        [Range(1, 10, ErrorMessage = "El dolor debe estar entre 1 y 10.")]
        public int PainScale { get; set; }

        [Range(0, 100, ErrorMessage = "El porcentaje debe ir de 0 a 100.")]
        public double RangeOfMotion { get; set; }

        [Range(1, 5, ErrorMessage = "La fuerza debe estar entre 1 y 5.")]
        public int MuscleStrength { get; set; }
        public KinesiologyMetricEnums.Gait Gait { get; set; } 
        public KinesiologyMetricEnums.Edema Edema { get; set; }
        public KinesiologyMetricEnums.FunctionalTests FunctionalTest { get; set; } 
        public string FunctionalTestResult {  get; set; } = string.Empty;

        public Session Session { get; set; } = null!;
    }
}
