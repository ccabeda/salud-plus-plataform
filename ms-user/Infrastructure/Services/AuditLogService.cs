using Application.DTOs;
using Application.Interfaces.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;

namespace Infrastructure.Services;

public class AuditLogService : IAuditLogService
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly string? _auditLogBaseUrl;
    private readonly string _createAuditLogPath;

    public AuditLogService(
        HttpClient httpClient,
        IHttpContextAccessor httpContextAccessor,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
        _auditLogBaseUrl = configuration["ExternalServices:AuditLogBaseUrl"];
        _createAuditLogPath = configuration["ExternalServices:CreateAuditLogBasePath"]
            ?? "/api/v1/clinics/{clinicId}/audit-logs";
    }

    public async Task CreateAuditLog(CreateAuditLogRequest logRequest)
    {
        if (string.IsNullOrWhiteSpace(_auditLogBaseUrl))
        {
            throw new InvalidOperationException("La URL base del microservicio History no está configurada.");
        }

        var newLog = new
        {
            UserId = logRequest.UserId,
            Action = logRequest.Action,
            EntityType = logRequest.EntityType,
            EntityId = logRequest.EntityId,
            Details = logRequest.Details
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, BuildRequestUri())
        {
            Content = JsonContent.Create(newLog)
        };

        request.ForwardAuthorizationHeader(_httpContextAccessor);

        var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException($"No se pudo crear el log. {message}");
        }
    }

    private string BuildRequestUri()
    {
        var clinicId = GetClinicIdFromToken();
        var baseUrl = _auditLogBaseUrl!.TrimEnd('/');
        var path = _createAuditLogPath
            .Replace("{clinicId}", clinicId.ToString())
            .TrimStart('/');

        return $"{baseUrl}/{path}";
    }

    private int GetClinicIdFromToken()
    {
        var clinicIdClaim = _httpContextAccessor.HttpContext?
            .User?
            .FindFirst("clinicId")?.Value;

        if (int.TryParse(clinicIdClaim, out var clinicId))
        {
            return clinicId;
        }

        throw new InvalidOperationException("No se pudo identificar la clínica del usuario autenticado.");
    }
}
