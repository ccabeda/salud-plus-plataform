using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Sessions.Commands
{
    public class CreateSpeechSessionCommand : CreateSessionCommand
    {
        [Range(0, 100, ErrorMessage = "El porcentaje debe ir de 0 a 100.")]
        public double SpeechIntelligibility { get; set; }
        public SpeechTherapyMetricEnums.Fluency Fluency { get; set; }
        public SpeechTherapyMetricEnums.VocalPitch VocalPitch { get; set; }
        public SpeechTherapyMetricEnums.SpeechRate SpeechRate { get; set; }
        public SpeechTherapyMetricEnums.AuditoryComprehension AuditoryComprehension { get; set; }
    }
}

