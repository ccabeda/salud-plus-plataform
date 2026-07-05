using Application.DTOs;
using Application.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Infrastructure.Services.Microservices
{
    public class MicroserviceAppointment : IMicroserviceAppointment
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        private readonly string _userBaseUrl;

        public MicroserviceAppointment(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _baseUrl = configuration["ExternalServices:AppointmentBaseUrl"];
            _userBaseUrl = configuration["ExternalServices:UserBaseUrl"];
        }

        public async Task<AppointmentPaymentDto> GetAppointmentForPaymentAsync(Guid appointmentId, int clinicId = 1)
        {
            if (string.IsNullOrWhiteSpace(_baseUrl))
                throw new InvalidOperationException("AppointmentBaseUrl no configurada.");

            var token = await GetTokenAsync();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var url = $"{_baseUrl.TrimEnd('/')}/api/v1/clinics/{clinicId}/appointments/{appointmentId}/payment";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"Error MS-Appointment: {error}");
            }

            var result = await response.Content.ReadFromJsonAsync<AppointmentPaymentDto>();

            return result
                   ?? throw new InvalidOperationException("No se pudo deserializar Appointment.");
        }

        public async Task MarkAppointmentAsPaidAsync(Guid appointmentId, DateTime paidAt, int clinicId = 1)
        {
            if (string.IsNullOrWhiteSpace(_baseUrl))
                throw new InvalidOperationException("AppointmentBaseUrl no configurada.");

            var token = await GetTokenAsync();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var url = $"{_baseUrl.TrimEnd('/')}/api/v1/clinics/{clinicId}/appointments/{appointmentId}/payment";

            var response = await _httpClient.PatchAsJsonAsync(url, new { paidAt });

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"Error al marcar turno pagado en MS-Appointment: {error}");
            }
        }

        private async Task<string> GetTokenAsync()
        {
            if (string.IsNullOrWhiteSpace(_userBaseUrl))
                throw new InvalidOperationException("UserBaseUrl no configurada.");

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
