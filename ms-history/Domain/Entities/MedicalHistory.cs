namespace Domain.Entities;

public class MedicalHistory
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public int ProfessionalId { get; set; }
    public int? ExerciseId { get; set; }
    public Exercise? Exercise { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime EndAt { get; set; }
    public string Details { get; set; } = string.Empty;
    public bool Complete { get; set; }
    public bool Failed { get; set; }
    public byte[]? AudioData { get; set; }

    public static MedicalHistory Create(
        int patientId,
        int professionalId,
        string details,
        int? exerciseId,
        DateTime createdAt,
        bool complete)
    {
        return new MedicalHistory
        {
            PatientId = patientId,
            ProfessionalId = professionalId,
            Details = details,
            ExerciseId = exerciseId,
            CreatedAt = createdAt,
            Complete = complete
        };
    }

    public static MedicalHistory CreateAssignedExercise(
        int patientId,
        int professionalId,
        int exerciseId,
        DateTime createdAt,
        DateTime endAt)
    {
        return new MedicalHistory
        {
            PatientId = patientId,
            ProfessionalId = professionalId,
            ExerciseId = exerciseId,
            CreatedAt = createdAt,
            EndAt = endAt,
            Complete = false,
            Details = string.Empty
        };
    }

    public void Update(
        int patientId,
        int professionalId,
        string details,
        int? exerciseId,
        bool complete,
        bool failed,
        DateTime endAt,
        byte[]? audioData)
    {
        PatientId = patientId;
        ProfessionalId = professionalId;
        Details = details;
        ExerciseId = exerciseId;
        Complete = complete;
        Failed = failed;
        EndAt = endAt;

        if (audioData != null && audioData.Length > 0)
        {
            AudioData = audioData;
        }
    }

    public void CompleteExercise(DateTime completedAt, string? details, byte[]? audioData)
    {
        if (ExerciseId == null)
        {
            throw new InvalidOperationException("El historial médico no tiene un ejercicio asignado.");
        }

        if (Complete)
        {
            throw new InvalidOperationException("El ejercicio ya fue marcado como completado.");
        }

        if (Failed)
        {
            throw new InvalidOperationException("El ejercicio ha expirado y fue marcado como fallido, no puede ser completado.");
        }

        Complete = true;
        EndAt = completedAt;

        if (!string.IsNullOrWhiteSpace(details))
        {
            Details = details;
        }

        if (audioData != null && audioData.Length > 0)
        {
            AudioData = audioData;
        }
    }

    public void MarkAsFailed()
    {
        Failed = true;
    }
}
