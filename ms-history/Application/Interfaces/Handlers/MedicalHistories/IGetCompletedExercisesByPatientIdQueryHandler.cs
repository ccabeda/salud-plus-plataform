using Application.DTOs;
using Application.UseCases.MedicalHistories.Queries;

namespace Application.Interfaces.Handlers.MedicalHistories
{
    public interface IGetCompletedExercisesByPatientIdQueryHandler
    {
        Task<PagedResultDto<CompletedExerciseDto>> HandleAsync(GetCompletedExercisesByPatientIdQuery query);
    }
}