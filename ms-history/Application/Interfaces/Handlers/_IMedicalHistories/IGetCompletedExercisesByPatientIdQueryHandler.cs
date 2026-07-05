using Application.DTOs;
using Application.UseCases._MedicalHistories.Queries;

namespace Application.Interfaces.Handlers._IMedicalHistories
{
    public interface IGetCompletedExercisesByPatientIdQueryHandler
    {
        Task<PagedResultDto<CompletedExerciseDto>> HandleAsync(GetCompletedExercisesByPatientIdQuery query);
    }
}