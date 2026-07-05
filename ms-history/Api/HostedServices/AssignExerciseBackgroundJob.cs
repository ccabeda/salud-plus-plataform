using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace Api.HostedServices
{
    public class AssignExerciseBackgroundJob : BackgroundService
    {
        private readonly ILogger<AssignExerciseBackgroundJob> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly HttpClient _httpClient;
        private readonly string? _userBaseUrl;
        private readonly string? _appointmentBaseUrl;
        private readonly string? _serviceEmail;
        private readonly string? _servicePassword;

        public AssignExerciseBackgroundJob(
            ILogger<AssignExerciseBackgroundJob> logger,
            IServiceProvider serviceProvider,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _httpClient = httpClientFactory.CreateClient();
            _userBaseUrl = configuration["ExternalServices:UserBaseUrl"]?.TrimEnd('/');
            _appointmentBaseUrl = configuration["ExternalServices:AppointmentBaseUrl"]?.TrimEnd('/');
            _serviceEmail = configuration["ServiceAuth:Email"];
            _servicePassword = configuration["ServiceAuth:Password"];
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("AssignExerciseBackgroundJob iniciado.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessAppointmentsAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error ocurrido en el Background Job de asignación de ejercicios.");
                }

                await Task.Delay(TimeSpan.FromHours(4), stoppingToken);
            }
        }

        private async Task ProcessAppointmentsAsync(CancellationToken stoppingToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var medicalHistoryRepo = scope.ServiceProvider.GetRequiredService<IMedicalHistoryRepository>();
            var exerciseRepo = scope.ServiceProvider.GetRequiredService<IExerciseRepository>();
            var patientService = scope.ServiceProvider.GetRequiredService<IPatientService>();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            var patientIds = await GetAllPatientIdsAsync(stoppingToken);

            var nextAppointmentsArray = await GetNextAppointmentsAsync(patientIds, stoppingToken);
            
            var appointmentsDict = new Dictionary<int, JsonNode>();
            foreach (var node in nextAppointmentsArray)
            {
                var pId = node?["patientId"]?.GetValue<int>();
                if (pId.HasValue)
                {
                    appointmentsDict[pId.Value] = node;
                }
            }

            foreach (var patientId in patientIds)
            {
                if (stoppingToken.IsCancellationRequested) break;

                appointmentsDict.TryGetValue(patientId, out var nextAppointment);
                if (nextAppointment == null) continue;

                var professionalId = nextAppointment["professionalId"]?.GetValue<int>() ?? 0;
                var appointmentDateStr = nextAppointment["startAt"]?.GetValue<string>();
                if (professionalId == 0 || string.IsNullOrEmpty(appointmentDateStr)) continue;

                if (!DateTime.TryParse(appointmentDateStr, out DateTime appointmentDate)) continue;

                var histories = await medicalHistoryRepo.GetAllAsync();
                var pendingHistory = histories.FirstOrDefault(h => 
                    h.PatientId == patientId && 
                    h.ProfessionalId == professionalId && 
                    !h.Complete && 
                    !h.Failed);

                if (pendingHistory != null)
                {
                    if (pendingHistory.EndAt == appointmentDate)
                    {
                        continue;
                    }

                    _logger.LogInformation($"Paciente {patientId} falló el ejercicio {pendingHistory.ExerciseId}. Restando puntos.");
                    
                    var oldExercise = pendingHistory.ExerciseId.HasValue ? await exerciseRepo.GetByIdAsync(pendingHistory.ExerciseId.Value) : null;
                    if (oldExercise != null)
                    {
                        await patientService.AddPointsToPatientByIdAsync(patientId, -oldExercise.Score);
                    }
                    
                    pendingHistory.Failed = true;
                    await medicalHistoryRepo.UpdateAsync(pendingHistory);
                    await unitOfWork.SaveChangesAsync();
                }

                var discipline = await GetProfessionalDisciplineAsync(professionalId, stoppingToken);
                if (string.IsNullOrEmpty(discipline)) continue;

                var allExercises = await exerciseRepo.GetAllAsync();
                var normalizedDiscipline = NormalizeText(discipline);
                var exercisesByDiscipline = allExercises
                    .Where(e => NormalizeText(e.Category) == normalizedDiscipline)
                    .ToList();

                if (exercisesByDiscipline.Any())
                {
                    var random = new Random();
                    var selectedExercise = exercisesByDiscipline[random.Next(exercisesByDiscipline.Count)];

                    var newMedicalHistory = new MedicalHistory
                    {
                        PatientId = patientId,
                        ProfessionalId = professionalId,
                        ExerciseId = selectedExercise.Id,
                        CreatedAt = DateTime.UtcNow,
                        EndAt = appointmentDate, 
                        Complete = false,
                        Details = string.Empty
                    };

                    await medicalHistoryRepo.AddAsync(newMedicalHistory);
                    await unitOfWork.SaveChangesAsync();
                    
                    _logger.LogInformation($"Asignado ejercicio {selectedExercise.Id} a paciente {patientId} para el turno de la fecha {appointmentDate}");
                }
            }
        }

        private async Task<List<int>> GetAllPatientIdsAsync(CancellationToken stoppingToken)
        {
            var patientIds = new List<int>();
            if (string.IsNullOrEmpty(_userBaseUrl)) return patientIds;

            try
            {
                using var request = await CreateUserRequestAsync(
                    HttpMethod.Get,
                    "/api/v1/users?role=Patient&pageSize=1000",
                    stoppingToken);

                if (request == null)
                {
                    return patientIds;
                }

                var response = await _httpClient.SendAsync(request, stoppingToken);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync(stoppingToken);
                    var json = JsonNode.Parse(content);
                    var items = json?["items"]?.AsArray();
                    if (items != null)
                    {
                        foreach (var item in items)
                        {
                            var patientId = item?["patientId"]?.GetValue<int>();
                            if (patientId.HasValue) patientIds.Add(patientId.Value);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "No se pudo obtener la lista de pacientes de MS-User.");
            }
            return patientIds;
        }

        private async Task<JsonArray> GetNextAppointmentsAsync(List<int> patientIds, CancellationToken stoppingToken)
        {
            var jsonArray = new JsonArray();
            if (string.IsNullOrEmpty(_appointmentBaseUrl) || !patientIds.Any()) return jsonArray;

            foreach (var patientId in patientIds)
            {
                try
                {
                    using var request = await CreateServiceRequestAsync(
                        HttpMethod.Get,
                        $"{_appointmentBaseUrl}/api/v1/clinics/1/patients/{patientId}/appointments/next",
                        stoppingToken);

                    var response = await _httpClient.SendAsync(request, stoppingToken);
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync(stoppingToken);
                        if (string.IsNullOrWhiteSpace(content))
                        {
                            continue;
                        }

                        var parsedNode = JsonNode.Parse(content);
                        if (parsedNode != null)
                        {
                            jsonArray.Add(parsedNode);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, $"No se pudo obtener el proximo turno del paciente {patientId}.");
                }
            }

            return jsonArray;
        }

        private async Task<HttpRequestMessage> CreateServiceRequestAsync(
            HttpMethod method,
            string requestUri,
            CancellationToken stoppingToken)
        {
            var request = new HttpRequestMessage(method, requestUri);
            var authorization = await GetTokenAsync(stoppingToken);
            request.Headers.TryAddWithoutValidation("Authorization", authorization);
            return request;
        }

        private async Task<string?> GetProfessionalDisciplineAsync(int professionalId, CancellationToken stoppingToken)
        {
            if (string.IsNullOrEmpty(_userBaseUrl)) return null;

            try
            {
                using var request = await CreateUserRequestAsync(
                    HttpMethod.Get,
                    $"/api/v1/professionals/{professionalId}",
                    stoppingToken);

                if (request == null)
                {
                    return null;
                }

                var response = await _httpClient.SendAsync(request, stoppingToken);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync(stoppingToken);
                    var json = JsonNode.Parse(content);
                    
                    var disciplineName = json?["disciplineName"]?.GetValue<string>() ?? json?["specialityName"]?.GetValue<string>();
                    
                    return disciplineName ?? "Psicología";
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, $"No se pudo obtener la disciplina del profesional {professionalId}.");
            }
            return "Psicología";
        }

        private static string NormalizeText(string value)
        {
            var normalized = value.Normalize(NormalizationForm.FormD);
            var chars = normalized
                .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                .ToArray();

            return new string(chars).Normalize(NormalizationForm.FormC).ToUpperInvariant();
        }

        private async Task<HttpRequestMessage?> CreateUserRequestAsync(
            HttpMethod method,
            string path,
            CancellationToken stoppingToken)
        {
            if (string.IsNullOrWhiteSpace(_userBaseUrl))
            {
                return null;
            }

            var request = new HttpRequestMessage(method, $"{_userBaseUrl}{path}");
            var authorization = await GetTokenAsync(stoppingToken);
            request.Headers.TryAddWithoutValidation("Authorization", authorization);
            return request;
        }

        private async Task<string> GetTokenAsync(CancellationToken stoppingToken)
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

            var response = await _httpClient.SendAsync(request, stoppingToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("Error de autenticacion interna en MS-User.");
            }

            var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponseDto>(cancellationToken: stoppingToken);

            if (loginResponse == null || string.IsNullOrWhiteSpace(loginResponse.Token))
            {
                throw new InvalidOperationException("Token nulo o invalido.");
            }

            return $"Bearer {loginResponse.Token}";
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
