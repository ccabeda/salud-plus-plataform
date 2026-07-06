using Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Infrastructure.Services.Microservices;

public class HistoryAppointmentClient : IHistoryAppointmentClient
{
    private readonly HttpClient _httpClient;
    private readonly IServiceTokenProvider _serviceTokenProvider;
    private readonly ILogger<HistoryAppointmentClient> _logger;
    private readonly string? _appointmentBaseUrl;
    private readonly int _clinicId;

    public HistoryAppointmentClient(
        HttpClient httpClient,
        IServiceTokenProvider serviceTokenProvider,
        IConfiguration configuration,
        ILogger<HistoryAppointmentClient> logger)
    {
        _httpClient = httpClient;
        _serviceTokenProvider = serviceTokenProvider;
        _logger = logger;
        _appointmentBaseUrl = configuration["ExternalServices:AppointmentBaseUrl"]?.TrimEnd('/');
        _clinicId = configuration.GetValue("ServiceAuth:ClinicId", 1);
    }

    public async Task<Dictionary<int, NextAppointmentDto>> GetNextAppointmentsByPatientIdAsync(
        IReadOnlyCollection<int> patientIds,
        CancellationToken cancellationToken)
    {
        var appointments = new Dictionary<int, NextAppointmentDto>();
        if (string.IsNullOrWhiteSpace(_appointmentBaseUrl) || patientIds.Count == 0)
        {
            return appointments;
        }

        foreach (var patientId in patientIds)
        {
            try
            {
                using var request = await CreateAuthorizedRequestAsync(
                    HttpMethod.Get,
                    $"{_appointmentBaseUrl}/api/v1/clinics/{_clinicId}/patients/{patientId}/appointments/next",
                    cancellationToken);

                var response = await _httpClient.SendAsync(request, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    continue;
                }

                var appointment = await response.Content.ReadFromJsonAsync<NextAppointmentDto>(cancellationToken: cancellationToken);
                if (appointment != null)
                {
                    appointments[appointment.PatientId] = appointment;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "No se pudo obtener el próximo turno del paciente {PatientId}.", patientId);
            }
        }

        return appointments;
    }

    private async Task<HttpRequestMessage> CreateAuthorizedRequestAsync(
        HttpMethod method,
        string requestUri,
        CancellationToken cancellationToken)
    {
        var token = await _serviceTokenProvider.GetTokenAsync(cancellationToken);
        var request = new HttpRequestMessage(method, requestUri);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return request;
    }
}
