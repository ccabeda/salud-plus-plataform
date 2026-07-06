using Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Infrastructure.Services.Microservices;

public class HistoryUserClient : IHistoryUserClient
{
    private readonly HttpClient _httpClient;
    private readonly IServiceTokenProvider _serviceTokenProvider;
    private readonly ILogger<HistoryUserClient> _logger;
    private readonly string? _userBaseUrl;

    public HistoryUserClient(
        HttpClient httpClient,
        IServiceTokenProvider serviceTokenProvider,
        IConfiguration configuration,
        ILogger<HistoryUserClient> logger)
    {
        _httpClient = httpClient;
        _serviceTokenProvider = serviceTokenProvider;
        _logger = logger;
        _userBaseUrl = configuration["ExternalServices:UserBaseUrl"]?.TrimEnd('/');
    }

    public async Task<IReadOnlyList<int>> GetPatientIdsAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_userBaseUrl))
        {
            return [];
        }

        try
        {
            using var request = await CreateAuthorizedRequestAsync(
                HttpMethod.Get,
                $"{_userBaseUrl}/api/v1/users?role=Patient&pageSize=1000",
                cancellationToken);

            var response = await _httpClient.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return [];
            }

            var users = await response.Content.ReadFromJsonAsync<PagedUsersResponseDto>(cancellationToken: cancellationToken);
            return users?.Items
                .Where(user => user.PatientId.HasValue)
                .Select(user => user.PatientId!.Value)
                .ToList() ?? [];
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo obtener la lista de pacientes de MS-User.");
            return [];
        }
    }

    public async Task<string?> GetProfessionalDisciplineAsync(int professionalId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_userBaseUrl))
        {
            return null;
        }

        try
        {
            using var request = await CreateAuthorizedRequestAsync(
                HttpMethod.Get,
                $"{_userBaseUrl}/api/v1/professionals/{professionalId}",
                cancellationToken);

            var response = await _httpClient.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return "Psicología";
            }

            var professional = await response.Content.ReadFromJsonAsync<ProfessionalResponseDto>(cancellationToken: cancellationToken);
            return professional?.DisciplineName
                ?? professional?.SpecialityName
                ?? "Psicología";
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo obtener la disciplina del profesional {ProfessionalId}.", professionalId);
            return "Psicología";
        }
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

    private sealed class PagedUsersResponseDto
    {
        public List<UserResponseDto> Items { get; set; } = [];
    }

    private sealed class UserResponseDto
    {
        public int? PatientId { get; set; }
    }

    private sealed class ProfessionalResponseDto
    {
        public string? DisciplineName { get; set; }
        public string? SpecialityName { get; set; }
    }
}
