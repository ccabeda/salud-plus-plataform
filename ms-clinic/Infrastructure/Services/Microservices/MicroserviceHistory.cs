using System.Net.Http.Headers;
using System.Net.Http.Json;
using Application.DTOs;
using Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services.Microservices;

public class MicroserviceHistory : IMicroserviceHistory
{
    private readonly HttpClient _httpClient;
    private readonly IServiceTokenProvider _serviceTokenProvider;
    private readonly string _historyBaseUrl;

    public MicroserviceHistory(
        HttpClient httpClient,
        IServiceTokenProvider serviceTokenProvider,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _serviceTokenProvider = serviceTokenProvider;
        _historyBaseUrl = configuration["ExternalServices:HistoryBaseUrl"]
            ?? throw new InvalidOperationException("ExternalServices:HistoryBaseUrl no está configurado.");
    }

    public async Task CreateAuditLogAsync(PaymentAuditDto audit, int clinicId)
    {
        using var request = await CreateAuthorizedRequestAsync(
            HttpMethod.Post,
            $"{_historyBaseUrl.TrimEnd('/')}/api/v1/clinics/{clinicId}/audit-logs");

        request.Content = JsonContent.Create(audit);

        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException($"Error MS-History: {error}");
        }
    }

    private async Task<HttpRequestMessage> CreateAuthorizedRequestAsync(HttpMethod method, string url)
    {
        var token = await _serviceTokenProvider.GetTokenAsync();
        var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return request;
    }
}
