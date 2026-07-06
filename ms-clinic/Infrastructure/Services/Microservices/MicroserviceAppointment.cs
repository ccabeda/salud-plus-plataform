using System.Net.Http.Headers;
using System.Net.Http.Json;
using Application.DTOs;
using Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services.Microservices;

public class MicroserviceAppointment : IMicroserviceAppointment
{
    private readonly HttpClient _httpClient;
    private readonly IServiceTokenProvider _serviceTokenProvider;
    private readonly string _baseUrl;

    public MicroserviceAppointment(
        HttpClient httpClient,
        IServiceTokenProvider serviceTokenProvider,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _serviceTokenProvider = serviceTokenProvider;
        _baseUrl = configuration["ExternalServices:AppointmentBaseUrl"]
            ?? throw new InvalidOperationException("ExternalServices:AppointmentBaseUrl no está configurado.");
    }

    public async Task<AppointmentPaymentDto> GetAppointmentForPaymentAsync(Guid appointmentId, int clinicId)
    {
        using var request = await CreateAuthorizedRequestAsync(
            HttpMethod.Get,
            $"{_baseUrl.TrimEnd('/')}/api/v1/clinics/{clinicId}/appointments/{appointmentId}/payment");

        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException($"Error MS-Appointment: {error}");
        }

        return await response.Content.ReadFromJsonAsync<AppointmentPaymentDto>()
            ?? throw new InvalidOperationException("No se pudo deserializar la respuesta de MS-Appointment.");
    }

    public async Task MarkAppointmentAsPaidAsync(Guid appointmentId, DateTime paidAt, int clinicId)
    {
        using var request = await CreateAuthorizedRequestAsync(
            HttpMethod.Patch,
            $"{_baseUrl.TrimEnd('/')}/api/v1/clinics/{clinicId}/appointments/{appointmentId}/payment");

        request.Content = JsonContent.Create(new { paidAt });

        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException($"Error al marcar turno pagado en MS-Appointment: {error}");
        }
    }

    private async Task<HttpRequestMessage> CreateAuthorizedRequestAsync(HttpMethod method, string url)
    {
        var token = await _serviceTokenProvider.GetTokenAsync();
        var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return request;
    }
}
