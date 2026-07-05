using Application.DTOs;
using Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Nodes;

namespace Infrastructure.Services
{
    public class PatientService : IPatientService
    {
        private readonly HttpClient _httpClient;
        private readonly string? _userBaseUrl;
        private readonly string? _serviceEmail;
        private readonly string? _servicePassword;

        public PatientService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _userBaseUrl = configuration["ExternalServices:UserBaseUrl"]?.TrimEnd('/');
            _serviceEmail = configuration["ServiceAuth:Email"];
            _servicePassword = configuration["ServiceAuth:Password"];
        }

        public async Task<List<PatientDetailedData>> GetPatientDataFromPatientsIdsAsync(List<int> patientsIds)
        {
            if (string.IsNullOrWhiteSpace(_userBaseUrl))
            {
                throw new InvalidOperationException("La URL base de MS-User no está configurada.");
            }

            var patientsList = new List<PatientDetailedData>();
            var token = await GetTokenAsync(CancellationToken.None);

            foreach (var id in patientsIds)
            {
                var requestUri = $"{_userBaseUrl}/api/v1/patients/{id}";

                using var request = new HttpRequestMessage(HttpMethod.Get, requestUri);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var httpResponse = await _httpClient.SendAsync(request);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    patientsList.Add(new PatientDetailedData
                    {
                        PatientId = id,
                        FullName = $"Paciente #{id}",
                        UserId = id,
                        Level = "Bronce",
                        Points = 0
                    });

                    continue;
                }

                string jsonCrudo = await httpResponse.Content.ReadAsStringAsync();

                var nodoRaiz = JsonNode.Parse(jsonCrudo);

                if (nodoRaiz != null)
                {
                    int pId = nodoRaiz["id"]?.GetValue<int>() ?? 0;
                    int userId = nodoRaiz["userId"]?.GetValue<int>() ?? 0;
                    string name = nodoRaiz["name"]?.GetValue<string>() ?? string.Empty;
                    string surname = nodoRaiz["surname"]?.GetValue<string>() ?? string.Empty;
                    string level = nodoRaiz["level"]?.GetValue<string>() ?? string.Empty;
                    int points = nodoRaiz["points"]?.GetValue<int>() ?? 0;

                    if (pId == 0) pId = id;

                    patientsList.Add(new PatientDetailedData
                    {
                        PatientId = pId == 0 ? id : pId,
                        UserId = userId == 0 ? id : userId,
                        FullName = $"{name} {surname}".Trim(),
                        Level = level.Trim(),
                        Points = points
                    });
                }
            }

            return patientsList;
        }

        public async Task AddPointsToPatientByIdAsync(int patientId, int points)
        {
            if (string.IsNullOrWhiteSpace(_userBaseUrl))
            {
                throw new InvalidOperationException("La URL base de MS-User no está configurada.");
            }

            var patientDataRequest = new List<int> { patientId };
            var patientData = await GetPatientDataFromPatientsIdsAsync(patientDataRequest);

            if (!patientData.Any())
            {
                throw new InvalidOperationException($"No se encontraron datos del paciente {patientId}.");
            }

            var userId = patientData[0].UserId;

            var requestUri = $"{_userBaseUrl}/api/v1/patients/user/{userId}/points";

            using var request = new HttpRequestMessage(HttpMethod.Patch, requestUri)
            {
                Content = JsonContent.Create(new { points = points })
            };

            var token = await GetTokenAsync(CancellationToken.None);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var httpResponse = await _httpClient.SendAsync(request);

            if (!httpResponse.IsSuccessStatusCode)
            {
                var errorMessage = await httpResponse.Content.ReadAsStringAsync();

                throw new InvalidOperationException(
                    $"Error al contactar MS-User para asignar puntos al paciente userId {userId}: {errorMessage}"
                );
            }
        }

        private async Task<string> GetTokenAsync(CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(_userBaseUrl) ||
                string.IsNullOrWhiteSpace(_serviceEmail) ||
                string.IsNullOrWhiteSpace(_servicePassword))
            {
                throw new InvalidOperationException("La URL base de MS-User o las credenciales de servicio no estan configuradas.");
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

            var httpResponse = await _httpClient.SendAsync(request, cancellationToken);

            if (!httpResponse.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("Error de autenticacion interna en MS-User.");
            }

            var loginResponse = await httpResponse.Content.ReadFromJsonAsync<LoginResponseDto>(cancellationToken: cancellationToken);

            if (loginResponse == null || string.IsNullOrWhiteSpace(loginResponse.Token))
            {
                throw new InvalidOperationException("Token nulo o invalido.");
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
}
