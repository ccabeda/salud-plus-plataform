namespace Infrastructure.Services.Microservices;

public interface IHistoryUserClient
{
    Task<IReadOnlyList<int>> GetPatientIdsAsync(CancellationToken cancellationToken);
    Task<string?> GetProfessionalDisciplineAsync(int professionalId, CancellationToken cancellationToken);
}
