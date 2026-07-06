using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.UseCases.Sessions.Commands
{
    public class CreatePsychologySessionCommand : CreateSessionCommand
    {

        [Range(1, 10, ErrorMessage = "La escala de animo debe ir de 1 a 10.")]
        public int MoodScale { get; set; }

        [Range(1, 10, ErrorMessage = "La escala de ansiedad debe ir de 1 a 10.")]
        public int AnxietyLevel { get; set; }
        public PsychologyMetricEnums.TaskCompletion TaskCompletion { get; set; }
    }
}
