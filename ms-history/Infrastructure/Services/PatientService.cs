using Application.DTOs;
using Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Infrastructure.Services;

public class PatientService : IPatientService
{
    private readonly HttpClient _httpClient;
    private readonly IServiceTokenProvider _serviceTokenProvider;
    private readonly string? _userBaseUrl;

    public PatientService(
        HttpClient httpClient,
        IServiceTokenProvider serviceTokenProvider,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _serviceTokenProvider = serviceTokenProvider;
        _userBaseUrl = configuration["ExternalServices:UserBaseUrl"]?.TrimEnd('/');
    }

    public async Task<List<PatientDetailedData>> GetPatientDataFromPatientsIdsAsync(List<int> patientsIds)
    {
        EnsureUserBaseUrlConfigured();

        var patientsList = new List<PatientDetailedData>();
        var token = await _serviceTokenProvider.GetTokenAsync();

        foreach (var id in patientsIds)
        {
            using var request = CreateAuthorizedRequest(
                HttpMethod.Get,
                $"{_userBaseUrl}/api/v1/patients/{id}",
                token);

            var httpResponse = await _httpClient.SendAsync(request);

            if (!httpResponse.IsSuccessStatusCode)
            {
                patientsList.Add(CreateFallbackPatient(id));
                continue;
            }

            var patient = await httpResponse.Content.ReadFromJsonAsync<PatientResponseDto>();
            if (patient == null)
            {
                patientsList.Add(CreateFallbackPatient(id));
                continue;
            }

            patientsList.Add(new PatientDetailedData
            {
                PatientId = patient.Id == 0 ? id : patient.Id,
                UserId = patient.UserId == 0 ? id : patient.UserId,
                FullName = $"{patient.Name} {patient.Surname}".Trim(),
                Level = patient.Level.Trim(),
                Points = patient.Points
            });
        }

        return patientsList;
    }

    public async Task AddPointsToPatientByIdAsync(int patientId, int points)
    {
        EnsureUserBaseUrlConfigured();

        var patientData = await GetPatientDataFromPatientsIdsAsync([patientId]);
        if (patientData.Count == 0)
        {
            throw new InvalidOperationException($"No se encontraron datos del paciente {patientId}.");
        }

        var userId = patientData[0].UserId;
        var token = await _serviceTokenProvider.GetTokenAsync();

        using var request = CreateAuthorizedRequest(
            HttpMethod.Patch,
            $"{_userBaseUrl}/api/v1/patients/user/{userId}/points",
            token);

        request.Content = JsonContent.Create(new { points });

        var httpResponse = await _httpClient.SendAsync(request);

        if (!httpResponse.IsSuccessStatusCode)
        {
            var errorMessage = await httpResponse.Content.ReadAsStringAsync();

            throw new InvalidOperationException(
                $"Error al contactar MS-User para asignar puntos al paciente userId {userId}: {errorMessage}");
        }
    }

    private void EnsureUserBaseUrlConfigured()
    {
        if (string.IsNullOrWhiteSpace(_userBaseUrl))
        {
            throw new InvalidOperationException("La URL base de MS-User no está configurada.");
        }
    }

    private static HttpRequestMessage CreateAuthorizedRequest(HttpMethod method, string requestUri, string token)
    {
        var request = new HttpRequestMessage(method, requestUri);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return request;
    }

    private static PatientDetailedData CreateFallbackPatient(int patientId)
    {
        return new PatientDetailedData
        {
            PatientId = patientId,
            FullName = $"Paciente #{patientId}",
            UserId = patientId,
            Level = "Bronce",
            Points = 0
        };
    }

    private sealed class PatientResponseDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
        public int Points { get; set; }
    }
}
