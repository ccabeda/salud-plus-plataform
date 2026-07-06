using Application.DTOs;
using Application.Interfaces.Handlers.MedicalHistories;
using Application.Interfaces.Repositories;
using Application.UseCases.MedicalHistories.Queries;
using System.Linq;
using System.Threading.Tasks;

namespace Application.UseCases.MedicalHistories.Handlers
{
    public class GetPendingExerciseByPatientIdQueryHandler : IGetPendingExerciseByPatientIdQueryHandler
    {
        private readonly IMedicalHistoryRepository _repository;

        public GetPendingExerciseByPatientIdQueryHandler(IMedicalHistoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<PendingExerciseDto> HandleAsync(GetPendingExerciseByPatientIdQuery query)
        {
            var pendingHistory = await _repository.GetPendingExerciseByPatientIdAsync(query.PatientId)
                ?? throw new KeyNotFoundException($"No se encontró ningún ejercicio pendiente para el paciente {query.PatientId}.");

            var exercise = pendingHistory.Exercise
                ?? throw new KeyNotFoundException($"No se encontró el ejercicio con ID {pendingHistory.ExerciseId}.");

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
