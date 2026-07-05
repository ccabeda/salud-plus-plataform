using Domain.Enum;
using System.ComponentModel.DataAnnotations;

namespace MS_User.WebRequestDto
{
    public class CreatePsychologySessionWebRequest
    {
        [Required]
        public SessionEnums.Result Result { get; set; }
        public string Observations { get; set; } = string.Empty;
        [Required]
        public SessionEnums.GeneralEvolution GeneralEvolution { get; set; }
        public List<IFormFile>? Files { get; set; }

        [Range(1, 10, ErrorMessage = "La escala de animo debe ir de 1 a 10.")]
        public int MoodScale { get; set; }

        [Range(1, 10, ErrorMessage = "La escala de ansiedad debe ir de 1 a 10.")]
        public int AnxietyLevel { get; set; }
        public PsychologyMetricEnums.TaskCompletion TaskCompletion { get; set; }
    }
}
