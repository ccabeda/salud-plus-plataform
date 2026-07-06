using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.UseCases.MedicalHistories.Commands;

namespace Application.Interfaces.Handlers.MedicalHistories
{
    public interface ICompleteMedicalHistoryExerciseCommandHandler
    {
        Task<int> HandleAsync(CompleteMedicalHistoryExerciseCommand command);
    }
}