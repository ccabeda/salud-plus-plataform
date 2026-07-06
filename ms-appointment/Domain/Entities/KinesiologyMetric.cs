using Domain.Enums;

namespace Domain.Entities
{
    public class KinesiologyMetric
    {
        public Guid Id { get; set; }
        public Guid SessionId { get; set; }

        public int PainScale { get; set; }

        public double RangeOfMotion { get; set; }

        public int MuscleStrength { get; set; }
        public KinesiologyMetricEnums.Gait Gait { get; set; }
        public KinesiologyMetricEnums.Edema Edema { get; set; }
        public KinesiologyMetricEnums.FunctionalTests FunctionalTest { get; set; }
        public string FunctionalTestResult {  get; set; } = string.Empty;

        public Session Session { get; set; } = null!;
    }
}
