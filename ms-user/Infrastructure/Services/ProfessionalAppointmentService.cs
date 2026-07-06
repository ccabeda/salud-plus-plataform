using Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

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

        request.ForwardAuthorizationHeader(_httpContextAccessor);

        var response = await _httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException($"No se pudo validar si el profesional tiene turnos activos. {message}");
        }

        return await ReadExistsResponse(response);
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

        request.ForwardAuthorizationHeader(_httpContextAccessor);

        var response = await _httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException($"No se pudo validar si el paciente tiene turnos activos. {message}");
        }

        return await ReadExistsResponse(response);
    }

    private int GetClinicIdFromToken()
    {
        var clinicIdClaim = _httpContextAccessor.HttpContext?
            .User?
            .FindFirst("clinicId")?.Value;

        if (int.TryParse(clinicIdClaim, out var clinicId))
        {
            return clinicId;
        }

        throw new InvalidOperationException("No se pudo identificar la clínica del usuario autenticado.");
    }

    private static async Task<bool> ReadExistsResponse(HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();

        if (bool.TryParse(content, out var directBoolean))
        {
            return directBoolean;
        }

        using var document = JsonDocument.Parse(content);
        var root = document.RootElement;

        if (root.ValueKind is JsonValueKind.True or JsonValueKind.False)
        {
            return root.GetBoolean();
        }

        if (root.TryGetProperty("exists", out var existsProperty) &&
            existsProperty.ValueKind is JsonValueKind.True or JsonValueKind.False)
        {
            return existsProperty.GetBoolean();
        }

        throw new InvalidOperationException("La respuesta del microservicio de turnos no tiene el formato esperado.");
    }
}
