using Domain.Enum;
using System.ComponentModel.DataAnnotations;

namespace MS_User.WebRequestDto
{
    public class CreateOccupationalSessionWebRequest
    {
        [Required]
        public SessionEnums.Result Result { get; set; }
        public string Observations { get; set; } = string.Empty;
        [Required]
        public SessionEnums.GeneralEvolution GeneralEvolution { get; set; }
        public List<IFormFile>? Files { get; set; }


        [Range(1, 10, ErrorMessage = "La independencia debe ir de 1 a 10.")]
        public int IndependenceScale { get; set; }
        public OccupationalTherapyMetricEnums.MotorSkills FineMotorSkills { get; set; }
        public OccupationalTherapyMetricEnums.MotorSkills GrossMotorSkills { get; set; }
        public OccupationalTherapyMetricEnums.Orientation Orientation { get; set; }
        public OccupationalTherapyMetricEnums.CognitiveProcess Attention { get; set; }
        public OccupationalTherapyMetricEnums.CognitiveProcess Memory { get; set; }
    }
}
