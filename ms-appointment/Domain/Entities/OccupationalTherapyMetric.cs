using Domain.Enums;

namespace Domain.Entities
{
    public class OccupationalTherapyMetric
    {
        public Guid Id { get; set; }
        public Guid SessionId { get; set; }

        public int IndependenceScale { get; set; }
        public OccupationalTherapyMetricEnums.MotorSkills FineMotorSkills { get; set; }
        public OccupationalTherapyMetricEnums.MotorSkills GrossMotorSkills { get; set; }
        public OccupationalTherapyMetricEnums.Orientation Orientation { get; set; }
        public OccupationalTherapyMetricEnums.CognitiveProcess Attention { get; set; }
        public OccupationalTherapyMetricEnums.CognitiveProcess Memory { get; set; }

        public Session Session { get; set; } = null!;
    }
}
