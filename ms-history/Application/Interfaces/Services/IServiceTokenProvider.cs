namespace Application.Interfaces.Services;

public interface IServiceTokenProvider
{
    Task<string> GetTokenAsync(CancellationToken cancellationToken = default);
}
