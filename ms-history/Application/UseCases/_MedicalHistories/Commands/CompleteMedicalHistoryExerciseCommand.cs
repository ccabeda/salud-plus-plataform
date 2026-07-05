using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases._MedicalHistories.Commands
{
    public class CompleteMedicalHistoryExerciseCommand
    {
        public int MedicalHistoryId { get; set; }
        public string Details { get; set; } = string.Empty;
        public byte[]? AudioData { get; set; }
    }
}