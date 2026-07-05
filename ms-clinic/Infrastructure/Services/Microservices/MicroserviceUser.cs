using System.Net.Http.Headers;
using System.Net.Http.Json;
using Application.DTOs;
using Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services.Microservices
{
    public class MicroserviceUser : IMicroserviceUser
    {
        private readonly HttpClient _httpClient;
        private readonly string? _userBaseUrl;

        public MicroserviceUser(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _userBaseUrl = configuration["ExternalServices:UserBaseUrl"];
        }

        public async Task CreateServiceAccountAsync(string email, string password, string role, int clinicId)
        {
            if (string.IsNullOrWhiteSpace(_userBaseUrl))
                throw new InvalidOperationException("UserBaseUrl no configurada.");

            var token = await GetTokenAsync();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var payload = new
            {
                Email = email,
                Password = password,
                Role = role,
                ClinicId = clinicId
            };

            var response = await _httpClient.PostAsJsonAsync(
                $"{_userBaseUrl.TrimEnd('/')}/api/v1/service-accounts",
                payload);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"Error al crear cuenta de servicio en MS-User: {error}");
            }
        }

        public async Task<UserDetailResponse> GetUserById(int userId)
        {
            if (string.IsNullOrWhiteSpace(_userBaseUrl))
            {
                throw new InvalidOperationException(
                    "La URL base de MS-User no está configurada.");
            }

            var baseUrl = _userBaseUrl.TrimEnd('/');

            var requestUri =
                $"{baseUrl}/api/v1/users/{userId}";



            var token = await GetTokenAsync();

            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer",
                    token);



            var response =
                await _httpClient.GetAsync(requestUri);

            

            if (!response.IsSuccessStatusCode)
            {
                var error =
                    await response.Content.ReadAsStringAsync();

                throw new InvalidOperationException(
                    $"Error al consultar MS-User: {error}");
            }

            return await response.Content.ReadFromJsonAsync<UserDetailResponse>()
                   ?? throw new InvalidOperationException(
                       "No se pudo deserializar la respuesta.");
        }




        public async Task<string> GetTokenAsync()
        {
            if (string.IsNullOrWhiteSpace(_userBaseUrl))
            {
                throw new InvalidOperationException(
                    "La URL base de MS-User no está configurada.");
            }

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

                throw new InvalidOperationException(
                    $"Error al autenticar contra MS-User: {error}");
            }

            var loginResponse =
                await response.Content.ReadFromJsonAsync<LoginResponseDto>();

            return loginResponse?.Token
                   ?? throw new InvalidOperationException(
                       "No se recibió token desde MS-User.");
        }


    }
}
