using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Infrastructure.Services.Microservices;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Text;

namespace Infrastructure.Services;

public class ExerciseAssignmentService : IExerciseAssignmentService
{
    private readonly IMedicalHistoryRepository _medicalHistoryRepository;
    private readonly IExerciseRepository _exerciseRepository;
    private readonly IPatientService _patientService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IHistoryUserClient _userClient;
    private readonly IHistoryAppointmentClient _appointmentClient;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ILogger<ExerciseAssignmentService> _logger;

    public ExerciseAssignmentService(
        IMedicalHistoryRepository medicalHistoryRepository,
        IExerciseRepository exerciseRepository,
        IPatientService patientService,
        IUnitOfWork unitOfWork,
        IHistoryUserClient userClient,
        IHistoryAppointmentClient appointmentClient,
        IDateTimeProvider dateTimeProvider,
        ILogger<ExerciseAssignmentService> logger)
    {
        _medicalHistoryRepository = medicalHistoryRepository;
        _exerciseRepository = exerciseRepository;
        _patientService = patientService;
        _unitOfWork = unitOfWork;
        _userClient = userClient;
        _appointmentClient = appointmentClient;
        _dateTimeProvider = dateTimeProvider;
        _logger = logger;
    }

    public async Task AssignExercisesAsync(CancellationToken cancellationToken)
    {
        var patientIds = await _userClient.GetPatientIdsAsync(cancellationToken);
        var nextAppointments = await _appointmentClient.GetNextAppointmentsByPatientIdAsync(patientIds, cancellationToken);

        foreach (var patientId in patientIds)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!nextAppointments.TryGetValue(patientId, out var nextAppointment))
            {
                continue;
            }

            if (nextAppointment.ProfessionalId == 0 || nextAppointment.StartAt == default)
            {
                continue;
            }

            await MarkPreviousPendingExerciseAsFailedAsync(
                patientId,
                nextAppointment.ProfessionalId,
                nextAppointment.StartAt);

            var discipline = await _userClient.GetProfessionalDisciplineAsync(nextAppointment.ProfessionalId, cancellationToken);
            if (string.IsNullOrWhiteSpace(discipline))
            {
                continue;
            }

            var selectedExercise = await GetRandomExerciseByDisciplineAsync(discipline);
            if (selectedExercise == null)
            {
                continue;
            }

            var newMedicalHistory = MedicalHistory.CreateAssignedExercise(
                patientId,
                nextAppointment.ProfessionalId,
                selectedExercise.Id,
                _dateTimeProvider.UtcNow,
                nextAppointment.StartAt);

            await _medicalHistoryRepository.AddAsync(newMedicalHistory);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation(
                "Asignado ejercicio {ExerciseId} a paciente {PatientId} para el turno {AppointmentDate}.",
                selectedExercise.Id,
                patientId,
                nextAppointment.StartAt);
        }
    }

    private async Task MarkPreviousPendingExerciseAsFailedAsync(
        int patientId,
        int professionalId,
        DateTime appointmentDate)
    {
        var pendingHistory = await _medicalHistoryRepository.GetPendingExerciseByPatientAndProfessionalAsync(
            patientId,
            professionalId);

        if (pendingHistory == null || pendingHistory.EndAt == appointmentDate)
        {
            return;
        }

        _logger.LogInformation(
            "Paciente {PatientId} falló el ejercicio {ExerciseId}. Restando puntos.",
            patientId,
            pendingHistory.ExerciseId);

        var oldExercise = pendingHistory.ExerciseId.HasValue
            ? await _exerciseRepository.GetByIdAsync(pendingHistory.ExerciseId.Value)
            : null;

        if (oldExercise != null)
        {
            await _patientService.AddPointsToPatientByIdAsync(patientId, -oldExercise.Score);
        }

        pendingHistory.MarkAsFailed();
        await _medicalHistoryRepository.UpdateAsync(pendingHistory);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Exercise?> GetRandomExerciseByDisciplineAsync(string discipline)
    {
        var exercisesByDiscipline = (await _exerciseRepository.GetByCategoryAsync(discipline)).ToList();

        if (exercisesByDiscipline.Count == 0)
        {
            var normalizedDiscipline = NormalizeText(discipline);
            var exercises = await _exerciseRepository.GetAllAsync();
            exercisesByDiscipline = exercises
                .Where(exercise => NormalizeText(exercise.Category) == normalizedDiscipline)
                .ToList();
        }

        return exercisesByDiscipline.Count == 0
            ? null
            : exercisesByDiscipline[Random.Shared.Next(exercisesByDiscipline.Count)];
    }

    private static string NormalizeText(string value)
    {
        var normalized = value.Normalize(NormalizationForm.FormD);
        var chars = normalized
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            .ToArray();

        return new string(chars).Normalize(NormalizationForm.FormC).ToUpperInvariant();
    }
}
