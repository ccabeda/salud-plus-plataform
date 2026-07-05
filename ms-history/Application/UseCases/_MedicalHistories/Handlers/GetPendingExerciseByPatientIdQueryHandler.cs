using Application.DTOs;
using Application.Interfaces.Handlers._IMedicalHistories;
using Application.Interfaces.Repositories;
using Application.UseCases._MedicalHistories.Queries;
using System.Linq;
using System.Threading.Tasks;

namespace Application.UseCases._MedicalHistories.Handlers
{
    public class GetPendingExerciseByPatientIdQueryHandler : IGetPendingExerciseByPatientIdQueryHandler
    {
        private readonly IMedicalHistoryRepository _repository;
        private readonly IExerciseRepository _exerciseRepository;

        public GetPendingExerciseByPatientIdQueryHandler(
            IMedicalHistoryRepository repository,
            IExerciseRepository exerciseRepository)
        {
            _repository = repository;
            _exerciseRepository = exerciseRepository;
        }

        public async Task<PendingExerciseDto> HandleAsync(GetPendingExerciseByPatientIdQuery query)
        {
            var histories = await _repository.GetAllAsync();
            
            var pendingHistory = histories.FirstOrDefault(h => 
                h.PatientId == query.PatientId && 
                !h.Complete && 
                !h.Failed &&
                h.ExerciseId != null);

            if (pendingHistory == null)
            {
                return null;
            }

            var exercise = await _exerciseRepository.GetByIdWithContentAsync(pendingHistory.ExerciseId.Value);

            return new PendingExerciseDto
            {
                MedicalHistoryId = pendingHistory.Id,
                Exercise = exercise == null ? null : new ExerciseDto
                {
                    Id = exercise.Id,
                    Name = exercise.Name,
                    Description = exercise.Description,
                    Category = exercise.Category,
                    Type = exercise.Type,
                    Score = exercise.Score,
                    Configuration = exercise.Content?.Configuration
                }
            };
        }
    }
}
