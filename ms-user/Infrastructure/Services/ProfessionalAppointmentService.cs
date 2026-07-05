using Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services;

public class ProfessionalAppointmentService : IProfessionalAppointmentService
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly string? _appointmentBaseUrl;

    public ProfessionalAppointmentService(
        HttpClient httpClient,
        IHttpContextAccessor httpContextAccessor,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
        _appointmentBaseUrl = configuration["ExternalServices:AppointmentBaseUrl"]
            ?? configuration["ExternalServices:AgendaBaseUrl"];
    }

    public async Task<bool> HasActiveAppointments(int professionalId)
    {
        if (string.IsNullOrWhiteSpace(_appointmentBaseUrl))
        {
            throw new InvalidOperationException("La URL base del microservicio de turnos no esta configurada.");
        }

        var clinicId = GetClinicIdFromToken();
        var requestUri = $"{_appointmentBaseUrl.TrimEnd('/')}/api/v1/clinics/{clinicId}/professionals/{professionalId}/appointments/exists";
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
            var message = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException($"No se pudo validar si el profesional tiene turnos activos. {message}");
        }

        var content = await response.Content.ReadAsStringAsync();
        return AppointmentExists(content);
    }

    public async Task<bool> PatientHasActiveAppointments(int patientId)
    {
        if (string.IsNullOrWhiteSpace(_appointmentBaseUrl))
        {
            throw new InvalidOperationException("La URL base del microservicio de turnos no esta configurada.");
        }

        var clinicId = GetClinicIdFromToken();
        var requestUri = $"{_appointmentBaseUrl.TrimEnd('/')}/api/v1/clinics/{clinicId}/patients/{patientId}/appointments/exists";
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
            var message = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException($"No se pudo validar si el paciente tiene turnos activos. {message}");
        }

        var content = await response.Content.ReadAsStringAsync();
        return AppointmentExists(content);
    }

    private int GetClinicIdFromToken()
    {
        var clinicIdClaim = _httpContextAccessor.HttpContext?
            .User?
            .FindFirst("clinicId")?.Value;

        if (int.TryParse(clinicIdClaim, out var clinicId))
            return clinicId;

        return 1;
    }

    private static bool AppointmentExists(string content)
    {
        return content.Contains("true", StringComparison.OrdinalIgnoreCase);
    }
}
