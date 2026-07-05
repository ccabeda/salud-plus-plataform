using Application.DTOs;
using Application.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Infrastructure.Services.Microservices
{
    public class MicroserviceHistory : IMicroserviceHistory
    {
        private readonly HttpClient _httpClient;
        private readonly string _historyBaseUrl;
        private readonly string _userBaseUrl;

        public MicroserviceHistory(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _historyBaseUrl = configuration["ExternalServices:HistoryBaseUrl"]
                ?? throw new InvalidOperationException("HistoryBaseUrl no configurada");
            _userBaseUrl = configuration["ExternalServices:UserBaseUrl"]
                ?? throw new InvalidOperationException("UserBaseUrl no configurada");
        }

        public async Task CreateAuditLogAsync(PaymentAuditDto audit, int clinicId = 1)
        {
            var token = await GetTokenAsync();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.PostAsJsonAsync(
                $"{_historyBaseUrl.TrimEnd('/')}/api/v1/clinics/{clinicId}/audit-logs",
                audit);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"Error MS-History: {error}");
            }
        }

        private async Task<string> GetTokenAsync()
        {
            var loginRequest = new LoginRequest
            {
                Email = "clinic_service@salud.com",
                Password = "1234"
            };

            var response = await _httpClient.PostAsJsonAsync(
                $"{_userBaseUrl.TrimEnd('/')}/api/v1/auth/login",
                loginRequest);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"Error al autenticar contra MS-User: {error}");
            }

            var loginResult = await response.Content.ReadFromJsonAsync<LoginResponseDto>();

            return loginResult?.Token
                ?? throw new InvalidOperationException("No se recibió token desde MS-User.");
        }
    }
}
