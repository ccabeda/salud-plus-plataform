using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class SpeechMetricDto
    {
        public double SpeechIntelligibility { get; set; }
        public SpeechTherapyMetricEnums.Fluency Fluency { get; set; }
        public SpeechTherapyMetricEnums.VocalPitch VocalPitch { get; set; }
        public SpeechTherapyMetricEnums.SpeechRate SpeechRate { get; set; }
        public SpeechTherapyMetricEnums.AuditoryComprehension AuditoryComprehension { get; set; }

    }
}
