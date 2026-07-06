using System.Net.Http.Json;
using Application.DTOs;
using Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services.Microservices;

public class ServiceTokenProvider : IServiceTokenProvider
{
    private readonly HttpClient _httpClient;
    private readonly string _userBaseUrl;
    private readonly ServiceAuthSettings _settings;

    public ServiceTokenProvider(
        HttpClient httpClient,
        IConfiguration configuration,
        IOptions<ServiceAuthSettings> settings)
    {
        _httpClient = httpClient;
        _userBaseUrl = configuration["ExternalServices:UserBaseUrl"]
            ?? throw new InvalidOperationException("ExternalServices:UserBaseUrl no está configurado.");
        _settings = settings.Value;
    }

    public async Task<string> GetTokenAsync(CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_settings.Email) || string.IsNullOrWhiteSpace(_settings.Password))
        {
            throw new InvalidOperationException("ServiceAuth:Email y ServiceAuth:Password deben estar configurados.");
        }

        var loginRequest = new LoginRequest
        {
            Email = _settings.Email,
            Password = _settings.Password
        };

        using var response = await _httpClient.PostAsJsonAsync(
            $"{_userBaseUrl.TrimEnd('/')}/api/v1/auth/login",
            loginRequest,
            ct);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync(ct);
            throw new InvalidOperationException($"Error al autenticar contra MS-User: {error}");
        }

        var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponseDto>(cancellationToken: ct);

        return loginResponse?.Token
            ?? throw new InvalidOperationException("No se recibió token desde MS-User.");
    }
}
