using Application.DTOs;
using Application.UseCases._MedicalHistories.Queries;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers._IMedicalHistories
{
    public interface IGetPendingExerciseByPatientIdQueryHandler
    {
        Task<PendingExerciseDto> HandleAsync(GetPendingExerciseByPatientIdQuery query);
    }
}
