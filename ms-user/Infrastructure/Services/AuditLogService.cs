using Application.DTOs;
using Application.Interfaces.IServices;
using Domain.Entities;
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
            ?? "/api/v1/clinics/1/audit-logs";
    }

    public async Task<HttpResponseMessage> createAuditLog(CreateAuditLogRequest LogRequest)
    {
        if (string.IsNullOrWhiteSpace(_auditLogBaseUrl))
        {
            throw new InvalidOperationException("La URL base del microservicio History no está configurada.");
        }

        var newLog = new
        {
            UserId = LogRequest.UserId,
            Action = LogRequest.Action,
            EntityType = LogRequest.EntityType,
            EntityId = LogRequest.EntityId,
            Details = LogRequest.Details
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, BuildRequestUri())
        {
            Content = JsonContent.Create(newLog)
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
            Console.WriteLine($"Error al crear el log. StatusCode: {response.StatusCode}");
            var message = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException($"No se pudo crear el log. {message}");
        }

        var responseContent = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"Log creado exitosamente. Response: {responseContent}");

        return response;
    }

    private string BuildRequestUri()
    {
        var baseUrl = _auditLogBaseUrl!.TrimEnd('/');
        var path = _createAuditLogPath.TrimStart('/');

        return $"{baseUrl}/{path}";
    }
}
