

using Domain.Enums;

namespace Application.DTOs
{
    public class SessionDto
    {
        public Guid Id { get; set; }
        public SessionEnums.Result Result { get; set; }
        public string Observations { get; set; } = string.Empty;
        public SessionEnums.GeneralEvolution GeneralEvolution { get; set; }
        public DateTime StartAt { get; set; }
        public bool HasWorseningAlert { get; set; }

        //Metricas
        public KinesiologyMetricDto? KinesiologyMetric { get; set; }
        public SpeechMetricDto? SpeechMetric { get; set; }
        public OccupationalMetricDto? OccupationalMetric { get; set; }
        public PsychologyMetricDto? PsychologyMetric { get; set; }
    }
}
