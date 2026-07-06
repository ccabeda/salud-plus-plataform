using System.Net.Http.Headers;
using System.Net.Http.Json;
using Application.DTOs;
using Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services.Microservices;

public class MicroserviceUser : IMicroserviceUser
{
    private readonly HttpClient _httpClient;
    private readonly IServiceTokenProvider _serviceTokenProvider;
    private readonly string _userBaseUrl;

    public MicroserviceUser(
        HttpClient httpClient,
        IServiceTokenProvider serviceTokenProvider,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _serviceTokenProvider = serviceTokenProvider;
        _userBaseUrl = configuration["ExternalServices:UserBaseUrl"]
            ?? throw new InvalidOperationException("ExternalServices:UserBaseUrl no está configurado.");
    }

    public async Task CreateServiceAccountAsync(string email, string password, string role, int clinicId)
    {
        var payload = new
        {
            Email = email,
            Password = password,
            Role = role,
            ClinicId = clinicId
        };

        using var request = await CreateAuthorizedRequestAsync(
            HttpMethod.Post,
            $"{_userBaseUrl.TrimEnd('/')}/api/v1/service-accounts");

        request.Content = JsonContent.Create(payload);

        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException($"Error al crear cuenta de servicio en MS-User: {error}");
        }
    }

    public async Task<UserDetailResponse> GetUserById(int userId)
    {
        using var request = await CreateAuthorizedRequestAsync(
            HttpMethod.Get,
            $"{_userBaseUrl.TrimEnd('/')}/api/v1/users/{userId}");

        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException($"Error al consultar MS-User: {error}");
        }

        return await response.Content.ReadFromJsonAsync<UserDetailResponse>()
            ?? throw new InvalidOperationException("No se pudo deserializar la respuesta de MS-User.");
    }

    public Task<string> GetTokenAsync()
    {
        return _serviceTokenProvider.GetTokenAsync();
    }

    private async Task<HttpRequestMessage> CreateAuthorizedRequestAsync(HttpMethod method, string url)
    {
        var token = await _serviceTokenProvider.GetTokenAsync();
        var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return request;
    }
}
