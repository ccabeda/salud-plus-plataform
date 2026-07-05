using Domain.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class SpeechTherapyMetric
    {
        public Guid Id { get; set; }
        public Guid SessionId { get; set; }

        [Range(0, 100, ErrorMessage = "El porcentaje debe ir de 0 a 100.")]
        public double SpeechIntelligibility { get; set; } // 0.00 a 100.00
        public SpeechTherapyMetricEnums.Fluency Fluency { get; set; }
        public SpeechTherapyMetricEnums.VocalPitch VocalPitch { get; set; }
        public SpeechTherapyMetricEnums.SpeechRate SpeechRate { get; set; }
        public SpeechTherapyMetricEnums.AuditoryComprehencion AuditoryComprehencion { get; set; } 

        public Session Session { get; set; } = null!;
    }
}
