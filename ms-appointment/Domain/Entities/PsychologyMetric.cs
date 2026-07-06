using Domain.Enums;

namespace Domain.Entities
{
    public class PsychologyMetric
    {
        public Guid Id { get; set; }
        public Guid SessionId { get; set; }

        public int MoodScale { get; set; }

        public int AnxietyLevel { get; set; }
        public PsychologyMetricEnums.TaskCompletion TaskCompletion { get; set; }

        public Session Session { get; set; } = null!;
    }
}
