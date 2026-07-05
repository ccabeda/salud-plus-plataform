namespace Application.Interfaces.Services;

public interface IProfessionalAppointmentService
{
    Task<bool> HasActiveAppointments(int professionalId);
    Task<bool> PatientHasActiveAppointments(int patientId);
}
