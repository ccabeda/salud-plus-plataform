using Application.DTOs;
using Application.Interfaces.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;


namespace Infrastructure.Services
{
    public class MicroserviceUser : IMicroserviceUser
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;
        private readonly ILogger<MicroserviceUser> _logger;
        private readonly string? _userBaseUrl;
        public MicroserviceUser(
            HttpClient httpClient,
            IHttpContextAccessor httpContextAccessor,
            IConfiguration configuration,
            ILogger<MicroserviceUser> logger)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
            _logger = logger;
            _userBaseUrl = configuration["ExternalServices:UserBaseUrl"];
        }
        public async Task<string> GetTokenAsync()
        {
            if (string.IsNullOrWhiteSpace(_userBaseUrl))
            {
                throw new InvalidOperationException("La URL base de MS-User no está configurada.");
            }

            var baseUrl = _userBaseUrl.TrimEnd('/');

            var requestUri = $"{baseUrl}/api/v1/auth/login";

            var email = _configuration["InternalServicesAuth:Email"] ?? "appointment_c1@salud.com";
            var password = _configuration["InternalServicesAuth:Password"] ?? "1234";

            var loginRequest = new LoginRequest
            {
                Email = email,
                Password = password
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, requestUri)
            {
                Content = JsonContent.Create(loginRequest)
            };

            var httpResponse = await _httpClient.SendAsync(request);

            if (!httpResponse.IsSuccessStatusCode)
                throw new InvalidOperationException("Error de autenticación interna en MS-User.");

            var loginResponse = await httpResponse.Content.ReadFromJsonAsync<LoginResponseDto>();

            if (loginResponse == null || string.IsNullOrWhiteSpace(loginResponse.Token))
            {
                throw new InvalidOperationException("Token nulo o inválido.");
            }

            return $"Bearer {loginResponse.Token}";
        }

        private string GetUserBaseUrl()
        {
            if (string.IsNullOrWhiteSpace(_userBaseUrl))
            {
                throw new InvalidOperationException("La URL base de MS-User no está configurada.");
            }

            return _userBaseUrl.TrimEnd('/');
        }

        private string? GetAuthorizationHeader(string? tokenInMemory = null)
        {
            if (!string.IsNullOrWhiteSpace(tokenInMemory))
            {
                return tokenInMemory;
            }

            return _httpContextAccessor.HttpContext?
                .Request
                .Headers
                .Authorization
                .ToString();
        }

        private void AddAuthorization(HttpRequestMessage request, string? tokenInMemory = null)
        {
            var authorization = GetAuthorizationHeader(tokenInMemory);

            if (!string.IsNullOrWhiteSpace(authorization))
            {
                request.Headers.TryAddWithoutValidation("Authorization", authorization);
            }
        }

        public async Task<List<SecretaryDataDto>> GetSecretariesByClinicIdAsync(int clinicId, string? tokenInMemory = null) 
        {
            var secretaries = new List<SecretaryDataDto>();

            if (string.IsNullOrWhiteSpace(_userBaseUrl))
            {
                throw new InvalidOperationException("La URL base de MS-User no está configurada.");
            }

            var baseUrl = _userBaseUrl.TrimEnd('/');
            var requestUri = $"{baseUrl}/api/v1/users/secretaries?clinicId={clinicId}";
            using var request = new HttpRequestMessage(HttpMethod.Get, requestUri);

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

            var httpResponse = await _httpClient.SendAsync(request);

            if (!httpResponse.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "No se pudieron obtener secretarias de MS-User para la clinica {ClinicId}. StatusCode: {StatusCode}",
                    clinicId,
                    httpResponse.StatusCode);
                return secretaries;
            }

            string jsonCrudo = await httpResponse.Content.ReadAsStringAsync();

            var jsonArray = JsonNode.Parse(jsonCrudo)?.AsArray();

            if (jsonArray != null)
            {
                foreach (var secretary in jsonArray)
                {
                    if (secretary != null)
                    {
                        int id = secretary["id"]?.GetValue<int>() ?? 0;
                        string name = secretary["name"]?.GetValue<string>() ?? string.Empty;
                        string surname = secretary["surname"]?.GetValue<string>() ?? string.Empty;
                        string email = secretary["email"]?.GetValue<string>() ?? string.Empty;

                        secretaries.Add(new SecretaryDataDto
                        {
                            Id = id,
                            FullName = $"{name} {surname}".Trim(),
                            Email = email.Trim(),
                        });
                    }
                }
            }
            return secretaries;
        }


        public async Task<List<ProfessionalData>> GetProfessionalIdsByDisciplineAsync(int disciplineId)
        {
            if (string.IsNullOrWhiteSpace(_userBaseUrl))
            {
                throw new InvalidOperationException("La URL base de MS-User no está configurada.");
            }

            var baseUrl = _userBaseUrl.TrimEnd('/');
            var requestUri = $"{baseUrl}/api/v1/professionals/ids?disciplineId={disciplineId}";

            using var request = new HttpRequestMessage(HttpMethod.Get, requestUri);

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
                var errorMessage = await response.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"Error al consultar MS-User: {errorMessage}");
            }

            var apiResult = await response.Content.ReadFromJsonAsync<ProfessionalIdsByDisciplineResponse>(
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (apiResult?.Professionals == null)
            {
                return new List<ProfessionalData>();
            }

            var professionalsData = await this.GetProfessionalNamesFromProfessionalIdsAsync(apiResult);

            return professionalsData.Select(p => new ProfessionalData {
                ProfessionalId = p.ProfessionalId,
                FullName = p.FullName
            }).ToList();
        }

        public async Task<List<ProfessionalDetailedData>> GetProfessionalNamesFromProfessionalIdsAsync(ProfessionalIdsByDisciplineResponse response, string? tokenInMemory = null)
        {
            var professionalsList = new List<ProfessionalDetailedData>();
            var professionalIds = response.Professionals
                .Select(p => p.ProfessionalId)
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            if (professionalIds.Count == 0)
            {
                return professionalsList;
            }

            var baseUrl = GetUserBaseUrl();
            var requestUri = $"{baseUrl}/api/v1/professionals/ids";

            using var request = new HttpRequestMessage(HttpMethod.Post, requestUri)
            {
                Content = JsonContent.Create(professionalIds)
            };

            AddAuthorization(request, tokenInMemory);

            var httpResponse = await _httpClient.SendAsync(request);

            if (!httpResponse.IsSuccessStatusCode)
            {
                var errorMessage = await httpResponse.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"Error al consultar MS-User para profesionales: {errorMessage}");
            }

            var userProfessionals = await httpResponse.Content.ReadFromJsonAsync<List<JsonNode>>(
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            foreach (var professional in userProfessionals ?? new List<JsonNode>())
            {
                if (professional == null) continue;

                var pId = professional["professionalId"]?.GetValue<int>() ?? 0;
                var name = professional["name"]?.GetValue<string>() ?? string.Empty;
                var surname = professional["surname"]?.GetValue<string>() ?? string.Empty;
                var email = professional["email"]?.GetValue<string>() ?? string.Empty;
                var specialityName = professional["specialityName"]?.GetValue<string>() ?? string.Empty;
                var disciplineName = professional["disciplineName"]?.GetValue<string>() ?? string.Empty;

                professionalsList.Add(new ProfessionalDetailedData
                {
                    ProfessionalId = pId,
                    FullName = $"{name} {surname}".Trim(),
                    Email = email.Trim(),
                    SpecialityName = specialityName.Trim(),
                    DisciplineName = disciplineName.Trim(),
                });
            }

            return professionalsList;
        }

        public async Task<List<PatientData>> GetPatientNamesFromPatientsIdsAsync(List<int> patientsIds)
        {
            var patientsData = await this.GetPatientDataFromPatientsIdsAsync(patientsIds);

            var patientsNames = patientsData.Select(data => new PatientData
            {
                PatientId = data.PatientId,
                FullName = data.FullName ?? string.Empty
            }).ToList();
            return patientsNames;
        }

        public async Task<List<PatientDetailedData>> GetPatientDataFromPatientsIdsAsync(List<int> patientsIds, string? tokenInMemory = null)
        {
            var patientsList = new List<PatientDetailedData>();
            var cleanPatientIds = patientsIds
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            if (cleanPatientIds.Count == 0)
            {
                return patientsList;
            }

            var baseUrl = GetUserBaseUrl();
            var requestUri = $"{baseUrl}/api/v1/patients/ids";

            using var request = new HttpRequestMessage(HttpMethod.Post, requestUri)
            {
                Content = JsonContent.Create(cleanPatientIds)
            };

            AddAuthorization(request, tokenInMemory);

            var httpResponse = await _httpClient.SendAsync(request);

            if (!httpResponse.IsSuccessStatusCode)
            {
                return cleanPatientIds.Select(id => new PatientDetailedData
                {
                    PatientId = id,
                    FullName = $"Paciente #{id}",
                    UserId = id,
                    Level = "Bronce",
                    Points = 0,
                }).ToList();
            }

            var userPatients = await httpResponse.Content.ReadFromJsonAsync<List<JsonNode>>(
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            foreach (var patient in userPatients ?? new List<JsonNode>())
            {
                if (patient == null) continue;

                var pId = patient["id"]?.GetValue<int>() ?? 0;
                var userId = patient["userId"]?.GetValue<int>() ?? 0;
                var name = patient["name"]?.GetValue<string>() ?? string.Empty;
                var surname = patient["surname"]?.GetValue<string>() ?? string.Empty;
                var email = patient["email"]?.GetValue<string>() ?? string.Empty;
                var level = patient["level"]?.GetValue<string>() ?? string.Empty;
                var points = patient["points"]?.GetValue<int>() ?? 0;

                patientsList.Add(new PatientDetailedData
                {
                    PatientId = pId,
                    UserId = userId == 0 ? pId : userId,
                    FullName = $"{name} {surname}".Trim(),
                    Email = email.Trim(),
                    Level = level.Trim(),
                    Points = points,
                });
            }

            var foundPatientIds = patientsList.Select(patient => patient.PatientId).ToHashSet();
            var missingPatients = cleanPatientIds
                .Where(id => !foundPatientIds.Contains(id))
                .Select(id => new PatientDetailedData
                {
                    PatientId = id,
                    FullName = $"Paciente #{id}",
                    UserId = id,
                    Level = "Bronce",
                    Points = 0,
                });

            patientsList.AddRange(missingPatients);

            return patientsList;
        }

        public async Task AddPointsToPatientByIdAsync(int patientId, int points, string? tokenInMemory = null)
        {
            var patientDataRequest = new List<int>() { patientId };

            var patientData = new List<PatientDetailedData>();

            if (!string.IsNullOrWhiteSpace(tokenInMemory))
            {
                patientData = await this.GetPatientDataFromPatientsIdsAsync(patientDataRequest, tokenInMemory);
            }
            else
            {
                patientData = await this.GetPatientDataFromPatientsIdsAsync(patientDataRequest);
            }

            var patient = patientData.FirstOrDefault()
                ?? throw new InvalidOperationException($"No se encontro informacion del paciente {patientId}.");

            var userId = patient.UserId;

            var baseUrl = GetUserBaseUrl();

            var requestUri = $"{baseUrl}/api/v1/patients/user/{userId}/points";
            using var request = new HttpRequestMessage(HttpMethod.Patch, requestUri)
            {
                Content = JsonContent.Create(new { points = points })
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

            var httpResponse = await _httpClient.SendAsync(request);

            if (!httpResponse.IsSuccessStatusCode)
            {
                var errorMessage = await httpResponse.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"Error al contactar MS-User para asignar puntos al paciente userId {userId} : {errorMessage}");
            }

            return;
        }

        public async Task AddPointsToPatientsByIdsAsync(List<int> patientIds, int points, string? tokenInMemory = null)
        {
            var cleanPatientIds = patientIds
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            if (cleanPatientIds.Count == 0)
            {
                return;
            }

            var patientData = await GetPatientDataFromPatientsIdsAsync(cleanPatientIds, tokenInMemory);
            var userIds = patientData
                .Select(patient => patient.UserId)
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            if (userIds.Count == 0)
            {
                throw new InvalidOperationException("No se encontraron usuarios asociados a los pacientes indicados.");
            }

            var baseUrl = GetUserBaseUrl();
            var requestUri = $"{baseUrl}/api/v1/patients/users/points";

            using var request = new HttpRequestMessage(HttpMethod.Patch, requestUri)
            {
                Content = JsonContent.Create(new { userIds, points })
            };

            AddAuthorization(request, tokenInMemory);

            var httpResponse = await _httpClient.SendAsync(request);

            if (!httpResponse.IsSuccessStatusCode)
            {
                var errorMessage = await httpResponse.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"Error al contactar MS-User para asignar puntos masivos a pacientes: {errorMessage}");
            }
        }

        public async Task<PatientDetailedData> GetPatientPointsByUserIdAsync(int userId)
        {
            var patientData = new PatientDetailedData();
            var baseUrl = GetUserBaseUrl();


            var requestUri = $"{baseUrl}/api/v1/patients/user/{userId}/points/";

            using var request = new HttpRequestMessage(HttpMethod.Get, requestUri);

            var authorization = _httpContextAccessor.HttpContext?
                .Request
                .Headers
                .Authorization
                .ToString();


            if (!string.IsNullOrWhiteSpace(authorization))
            {
                request.Headers.TryAddWithoutValidation("Authorization", authorization);
            }

            var httpResponse = await _httpClient.SendAsync(request);

            if (!httpResponse.IsSuccessStatusCode)
            {
                return new PatientDetailedData
                {
                    PatientId = userId,
                    FullName = $"Paciente #{userId}",
                    UserId = userId,
                    Level = "Bronce",
                    Points = 0,
                };
            }

            string jsonCrudo = await httpResponse.Content.ReadAsStringAsync();

            var nodoRaiz = JsonNode.Parse(jsonCrudo);

            if (nodoRaiz != null)
            {
                int pId = nodoRaiz["patientId"]?.GetValue<int>() ?? 0;
                int sId = nodoRaiz["userId"]?.GetValue<int>() ?? 0;
                string level = nodoRaiz["level"]?.GetValue<string>() ?? string.Empty;
                int points = nodoRaiz["points"]?.GetValue<int>() ?? 0;

                if (pId == 0) pId = userId;

                patientData = new PatientDetailedData
                {
                    PatientId = pId,
                    UserId = sId == 0 ? userId : sId,
                    Level = level.Trim(),
                    Points = points,
                };
            }
            return patientData;
        }

        public async Task<decimal> GetSpecialityPriceByProfessionalIdAsync(
            int professionalId,
            string? tokenInMemory = null)
        {
            if (string.IsNullOrWhiteSpace(_userBaseUrl))
                throw new InvalidOperationException("La URL base de MS-User no está configurada.");

            var baseUrl = _userBaseUrl.TrimEnd('/');
            var requestUri = $"{baseUrl}/api/v1/professionals/{professionalId}/precio";

            using var request = new HttpRequestMessage(HttpMethod.Get, requestUri);

            string? authorization = !string.IsNullOrWhiteSpace(tokenInMemory)
                ? tokenInMemory
                : _httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();

            if (!string.IsNullOrWhiteSpace(authorization))
                request.Headers.TryAddWithoutValidation("Authorization", authorization);

            var httpResponse = await _httpClient.SendAsync(request);

            if (!httpResponse.IsSuccessStatusCode)
            {
                var errorMessage = await httpResponse.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"Error al consultar MS-User: {errorMessage}");
            }

            var jsonCrudo = await httpResponse.Content.ReadAsStringAsync();
            var nodoRaiz = JsonNode.Parse(jsonCrudo);

            return nodoRaiz?["price"]?.GetValue<decimal>() ?? 0;
        }
    }
}
