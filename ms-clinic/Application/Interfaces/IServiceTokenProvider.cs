namespace Application.Interfaces;

public interface IServiceTokenProvider
{
    Task<string> GetTokenAsync(CancellationToken ct = default);
}
