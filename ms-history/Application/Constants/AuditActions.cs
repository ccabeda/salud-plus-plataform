namespace Application.Constants;

public static class AuditActions
{
    public const string PayAppointment = "PayAppointment";
    public const string UserCreation = "UserCreation";
    public const string UserDelete = "UserDelete";
    public const string PatientAbsenceAlert = "PatientAbsenceAlert";
    public const string PatientWorseningAlert = "PatientWorseningAlert";
    public const string ProfessionalScheduleBlocked = "ProfessionalScheduleBlocked";
    public const string CompleteExercise = "COMPLETE_EXERCISE";

    private static readonly HashSet<string> ValidActions =
    [
        PayAppointment,
        UserCreation,
        UserDelete,
        PatientAbsenceAlert,
        PatientWorseningAlert,
        ProfessionalScheduleBlocked,
        CompleteExercise
    ];

    public static bool IsValid(string action)
    {
        return ValidActions.Contains(action);
    }
}
