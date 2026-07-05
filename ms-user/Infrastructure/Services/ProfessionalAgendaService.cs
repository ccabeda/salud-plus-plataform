using Application.DTOs;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;

namespace Infrastructure.Services;

public class ProfessionalAgendaService : IProfessionalAgendaService
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly string? _agendaBaseUrl;
    private readonly string _createProfessionalAgendaPath;

    public ProfessionalAgendaService(
        HttpClient httpClient,
        IHttpContextAccessor httpContextAccessor,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
        _agendaBaseUrl = configuration["ExternalServices:AgendaBaseUrl"];
        _createProfessionalAgendaPath =
            configuration["ExternalServices:CreateProfessionalAgendaPath"] ??
            "/api/v1/clinics/{clinicId}/professionals/{professionalId}/agenda";
    }

    public async Task CreateProfessionalAgenda(int professionalId, List<CreateProfessionalAgendaRequest>? agendas)
    {
        if (agendas is null || agendas.Count == 0)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(_agendaBaseUrl))
        {
            throw new InvalidOperationException("La URL base del microservicio de agenda no esta configurada.");
        }

        var requestUri = BuildRequestUri(professionalId);
        using var request = new HttpRequestMessage(HttpMethod.Post, requestUri)
        {
            Content = JsonContent.Create(agendas)
        };

        var authorization = _httpContextAccessor.HttpContext?
            .Request
            .Headers
            .Authorization
            .ToString();

        if (!string.IsNullOrWhiteSpace(authorization))
        {
            request.Headers.TryAddWithoutValidation("Authorization", authorization);
        }

        var response = await _httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException($"No se pudo crear la agenda del profesional. {message}");
        }
    }

    private string BuildRequestUri(int professionalId)
    {
        var clinicId = GetClinicIdFromToken();
        var baseUrl = _agendaBaseUrl!.TrimEnd('/');
        var path = _createProfessionalAgendaPath
            .Replace("{clinicId}", clinicId.ToString())
            .Replace("{professionalId}", professionalId.ToString())
            .TrimStart('/');

        return $"{baseUrl}/{path}";
    }

    private int GetClinicIdFromToken()
    {
        var clinicIdClaim = _httpContextAccessor.HttpContext?
            .User?
            .FindFirst("clinicId")?.Value;

        if (int.TryParse(clinicIdClaim, out var clinicId))
            return clinicId;

        return 1;
    }
}
