using Domain.Enum;
using System.ComponentModel.DataAnnotations;

namespace MS_User.WebRequestDto
{
    public class CreateSpeechSessionWebRequest
    {
        [Required]
        public SessionEnums.Result Result { get; set; }
        public string Observations { get; set; } = string.Empty;
        [Required]
        public SessionEnums.GeneralEvolution GeneralEvolution { get; set; }
        public List<IFormFile>? Files { get; set; }

        [Range(0, 100, ErrorMessage = "El porcentaje debe ir de 0 a 100.")]
        public double SpeechIntelligibility { get; set; }
        public SpeechTherapyMetricEnums.Fluency Fluency { get; set; }
        public SpeechTherapyMetricEnums.VocalPitch VocalPitch { get; set; }
        public SpeechTherapyMetricEnums.SpeechRate SpeechRate { get; set; }
        public SpeechTherapyMetricEnums.AuditoryComprehencion AuditoryComprehencion { get; set; }
    }
}
