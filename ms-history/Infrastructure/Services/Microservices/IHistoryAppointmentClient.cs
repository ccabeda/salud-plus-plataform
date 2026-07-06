namespace Infrastructure.Services.Microservices;

public interface IHistoryAppointmentClient
{
    Task<Dictionary<int, NextAppointmentDto>> GetNextAppointmentsByPatientIdAsync(
        IReadOnlyCollection<int> patientIds,
        CancellationToken cancellationToken);
}
