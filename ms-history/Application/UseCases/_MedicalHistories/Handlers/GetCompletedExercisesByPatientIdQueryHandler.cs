using Application.DTOs;
using Application.Interfaces.Handlers._IMedicalHistories;
using Application.Interfaces.Repositories;
using Application.UseCases._MedicalHistories.Queries;

namespace Application.UseCases._MedicalHistories.Handlers
{
    public class GetCompletedExercisesByPatientIdQueryHandler : IGetCompletedExercisesByPatientIdQueryHandler
    {
        private readonly IMedicalHistoryRepository _repository;

        public GetCompletedExercisesByPatientIdQueryHandler(IMedicalHistoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagedResultDto<CompletedExerciseDto>> HandleAsync(GetCompletedExercisesByPatientIdQuery query)
        {
            var (items, totalCount) = await _repository.GetCompletedExercisesByPatientIdAsync(
                query.PatientId,
                query.ProfessionalId,
                query.PageNumber,
                query.PageSize
            );

            var completedExercises = items.Select(history => new CompletedExerciseDto
            {
                MedicalHistoryId = history.Id,
                PatientId = history.PatientId,
                ExerciseId = history.ExerciseId!.Value,
                ExerciseName = history.Exercise?.Name ?? string.Empty,
                ExerciseCategory = history.Exercise?.Category ?? string.Empty,
                ExerciseScore = history.Exercise?.Score ?? 0,
                Details = history.Details ?? string.Empty,
                CreatedAt = history.CreatedAt,
                CompletedAt = history.EndAt,
                HasAudio = history.AudioData != null && history.AudioData.Length > 0
            });

            return new PagedResultDto<CompletedExerciseDto>
            {
                TotalItems = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize),
                CurrentPage = query.PageNumber,
                PageSize = query.PageSize,
                Items = completedExercises
            };
        }
    }
}