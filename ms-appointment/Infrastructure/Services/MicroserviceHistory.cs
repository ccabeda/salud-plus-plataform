using Application.DTOs;
using Application.Interfaces.IService;
using Application.UseCases.AuditLogs.Commands;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class MicroserviceHistory : IMicroserviceHistory
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string? _userBaseUrl;
        private readonly int _clinicId;

        public MicroserviceHistory(
            HttpClient httpClient,
            IHttpContextAccessor httpContextAccessor,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
            _userBaseUrl = configuration["ExternalServices:HistoryBaseUrl"];
            _clinicId = configuration.GetValue("InternalServicesAuth:ClinicId", 1);
        }

        public async Task CreateOneAuditLogAsync(CreateAuditLogCommand auditlog, string? tokenInMemory = null)
        {
            if (string.IsNullOrWhiteSpace(_userBaseUrl))
            {
                throw new InvalidOperationException("La URL base de MS-History no está configurada.");
            }

            var baseUrl = _userBaseUrl.TrimEnd('/');
            var requestUri = $"{baseUrl}/api/v1/clinics/{_clinicId}/audit-logs";

            using var request = new HttpRequestMessage(HttpMethod.Post, requestUri)
            {
                Content = JsonContent.Create(auditlog)
            };

            string? authorization = null;

            if (!string.IsNullOrWhiteSpace(tokenInMemory))
            {
                authorization = tokenInMemory;
            }
            else
            {
                authorization = _httpContextAccessor.HttpContext?
                    .Request
                    .Headers
                    .Authorization
                    .ToString();
            }

            if (!string.IsNullOrWhiteSpace(authorization))
            {
                request.Headers.TryAddWithoutValidation("Authorization", authorization);
            }

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"Error al consultar MS-History: {errorMessage}");
            }
        }

        public async Task CreateAuditLogsByBulkAsync(List<CreateAuditLogCommand> bulk, string? tokenInMemory = null)
        {
            if (string.IsNullOrWhiteSpace(_userBaseUrl))
            {
                throw new InvalidOperationException("La URL base de MS-History no está configurada.");
            }

            var baseUrl = _userBaseUrl.TrimEnd('/');
            var requestUri = $"{baseUrl}/api/v1/clinics/{_clinicId}/audit-logs/bulk";

            using var request = new HttpRequestMessage(HttpMethod.Post, requestUri)
            {
                Content = JsonContent.Create(new { logs = bulk })
            };

            string? authorization = null;

            if (!string.IsNullOrWhiteSpace(tokenInMemory))
            {
                authorization = tokenInMemory;
            }
            else
            {
                authorization = _httpContextAccessor.HttpContext?
                    .Request
                    .Headers
                    .Authorization
                    .ToString();
            }

            if (!string.IsNullOrWhiteSpace(authorization))
            {
                request.Headers.TryAddWithoutValidation("Authorization", authorization);
            }

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"Error al consultar MS-History: {errorMessage}");
            }
        }
    }
}
