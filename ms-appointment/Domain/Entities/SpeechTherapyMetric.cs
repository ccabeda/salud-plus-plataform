using Domain.Enums;

namespace Domain.Entities
{
    public class SpeechTherapyMetric
    {
        public Guid Id { get; set; }
        public Guid SessionId { get; set; }

        public double SpeechIntelligibility { get; set; }
        public SpeechTherapyMetricEnums.Fluency Fluency { get; set; }
        public SpeechTherapyMetricEnums.VocalPitch VocalPitch { get; set; }
        public SpeechTherapyMetricEnums.SpeechRate SpeechRate { get; set; }
        public SpeechTherapyMetricEnums.AuditoryComprehension AuditoryComprehension { get; set; }

        public Session Session { get; set; } = null!;
    }
}
