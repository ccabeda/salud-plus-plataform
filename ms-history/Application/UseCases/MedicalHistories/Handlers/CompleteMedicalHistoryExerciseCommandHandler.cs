using Application.Constants;
using Application.Interfaces.Handlers.MedicalHistories;
using Application.Interfaces.Repositories;
using Application.UseCases.MedicalHistories.Commands;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.UseCases.MedicalHistories.Handlers
{
    public class CompleteMedicalHistoryExerciseCommandHandler : ICompleteMedicalHistoryExerciseCommandHandler
    {
        private readonly IMedicalHistoryRepository _medicalHistoryRepository;
        private readonly IExerciseRepository _exerciseRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPatientService _patientService;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public CompleteMedicalHistoryExerciseCommandHandler(
            IMedicalHistoryRepository medicalHistoryRepository,
            IExerciseRepository exerciseRepository,
            IUnitOfWork unitOfWork,
            IPatientService patientService,
            IAuditLogRepository auditLogRepository,
            IDateTimeProvider dateTimeProvider)
        {
            _medicalHistoryRepository = medicalHistoryRepository;
            _exerciseRepository = exerciseRepository;
            _unitOfWork = unitOfWork;
            _patientService = patientService;
            _auditLogRepository = auditLogRepository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<int> HandleAsync(CompleteMedicalHistoryExerciseCommand command)
        {
            var history = await _medicalHistoryRepository.GetByIdAsync(command.MedicalHistoryId);

            if (history == null)
            {
                throw new KeyNotFoundException($"No se encontró el historial médico con ID {command.MedicalHistoryId}.");
            }

            var exerciseId = history.ExerciseId
                ?? throw new InvalidOperationException("El historial médico no tiene un ejercicio asignado.");

            var exercise = await _exerciseRepository.GetByIdAsync(exerciseId);

            if (exercise == null)
            {
                throw new KeyNotFoundException($"No se encontró el ejercicio con ID {history.ExerciseId.Value}.");
            }

            history.CompleteExercise(_dateTimeProvider.UtcNow, command.Details, command.AudioData);

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                await _medicalHistoryRepository.UpdateAsync(history);

                var auditLog = new AuditLog
                {
                    Id = Guid.NewGuid(),
                    UserId = history.PatientId,
                    Action = AuditActions.CompleteExercise,
                    EntityType = "MedicalHistory",
                    EntityId = history.Id.ToString(),
                    Details = $"El paciente {history.PatientId} completó el ejercicio {exercise.Name} y recibió {exercise.Score} puntos.",
                    CreatedAt = _dateTimeProvider.UtcNow
                };

                await _auditLogRepository.AddAsync(auditLog);
                await _unitOfWork.SaveChangesAsync();

                await _patientService.AddPointsToPatientByIdAsync(history.PatientId, exercise.Score);

                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }

            return exercise.Score;
        }
    }
}
