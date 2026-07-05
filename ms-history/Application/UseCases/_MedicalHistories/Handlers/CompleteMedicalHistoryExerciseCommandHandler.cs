using Application.Interfaces.Handlers._IMedicalHistories;
using Application.Interfaces.Repositories;
using Application.UseCases._MedicalHistories.Commands;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.UseCases._MedicalHistories.Handlers
{
    public class CompleteMedicalHistoryExerciseCommandHandler : ICompleteMedicalHistoryExerciseCommandHandler
    {
        private readonly IMedicalHistoryRepository _medicalHistoryRepository;
        private readonly IExerciseRepository _exerciseRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPatientService _patientService;
        private readonly IAuditLogRepository _auditLogRepository;

        public CompleteMedicalHistoryExerciseCommandHandler(
            IMedicalHistoryRepository medicalHistoryRepository,
            IExerciseRepository exerciseRepository,
            IUnitOfWork unitOfWork,
            IPatientService patientService,
            IAuditLogRepository auditLogRepository)
        {
            _medicalHistoryRepository = medicalHistoryRepository;
            _exerciseRepository = exerciseRepository;
            _unitOfWork = unitOfWork;
            _patientService = patientService;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<int> HandleAsync(CompleteMedicalHistoryExerciseCommand command)
        {
            var history = await _medicalHistoryRepository.GetByIdAsync(command.MedicalHistoryId);

            if (history == null)
            {
                throw new KeyNotFoundException($"No se encontró el historial médico con ID {command.MedicalHistoryId}.");
            }

            if (history.ExerciseId == null)
            {
                throw new InvalidOperationException("El historial médico no tiene un ejercicio asignado.");
            }

            if (history.Complete)
            {
                throw new InvalidOperationException("El ejercicio ya fue marcado como completado.");
            }

            if (history.Failed)
            {
                throw new InvalidOperationException("El ejercicio ha expirado y fue marcado como fallido, no puede ser completado.");
            }

            var exercise = await _exerciseRepository.GetByIdAsync(history.ExerciseId.Value);

            if (exercise == null)
            {
                throw new KeyNotFoundException($"No se encontró el ejercicio con ID {history.ExerciseId.Value}.");
            }

            history.Complete = true;
            history.EndAt = DateTime.UtcNow;

            if (!string.IsNullOrWhiteSpace(command.Details))
            {
                history.Details = command.Details;
            }

            if (command.AudioData != null && command.AudioData.Length > 0)
            {
                history.AudioData = command.AudioData;
            }

            await _patientService.AddPointsToPatientByIdAsync(history.PatientId, exercise.Score);

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                await _medicalHistoryRepository.UpdateAsync(history);

                var auditLog = new AuditLog
                {
                    Id = Guid.NewGuid(),
                    UserId = history.PatientId,
                    Action = "COMPLETE_EXERCISE",
                    EntityType = "MedicalHistory",
                    EntityId = history.Id.ToString(),
                    Details = $"El paciente {history.PatientId} completó el ejercicio {exercise.Name} y recibió {exercise.Score} puntos.",
                    CreatedAt = DateTime.UtcNow
                };

                await _auditLogRepository.AddAsync(auditLog);
                await _unitOfWork.SaveChangesAsync();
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
