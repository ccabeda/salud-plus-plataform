using Application.DTOs;
using Application.UseCases.MedicalHistories.Queries;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers.MedicalHistories
{
    public interface IGetPendingExerciseByPatientIdQueryHandler
    {
        Task<PendingExerciseDto> HandleAsync(GetPendingExerciseByPatientIdQuery query);
    }
}
