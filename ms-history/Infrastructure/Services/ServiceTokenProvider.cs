using Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;

namespace Infrastructure.Services;

public class ServiceTokenProvider : IServiceTokenProvider
{
    private readonly HttpClient _httpClient;
    private readonly string? _userBaseUrl;
    private readonly string? _serviceEmail;
    private readonly string? _servicePassword;

    public ServiceTokenProvider(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _userBaseUrl = configuration["ExternalServices:UserBaseUrl"]?.TrimEnd('/');
        _serviceEmail = configuration["ServiceAuth:Email"];
        _servicePassword = configuration["ServiceAuth:Password"];
    }

    public async Task<string> GetTokenAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_userBaseUrl) ||
            string.IsNullOrWhiteSpace(_serviceEmail) ||
            string.IsNullOrWhiteSpace(_servicePassword))
        {
            throw new InvalidOperationException("La URL base de MS-User o las credenciales de servicio no están configuradas.");
        }

        var loginRequest = new LoginRequest
        {
            Email = _serviceEmail,
            Password = _servicePassword
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, $"{_userBaseUrl}/api/v1/auth/login")
        {
            Content = JsonContent.Create(loginRequest)
        };

        var response = await _httpClient.SendAsync(request, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException("Error de autenticación interna en MS-User.");
        }

        var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponseDto>(cancellationToken: cancellationToken);

        if (loginResponse == null || string.IsNullOrWhiteSpace(loginResponse.Token))
        {
            throw new InvalidOperationException("Token nulo o inválido.");
        }

        return loginResponse.Token;
    }

    private sealed class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    private sealed class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
    }
}
