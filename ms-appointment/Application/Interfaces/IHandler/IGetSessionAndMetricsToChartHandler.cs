

using Application.DTOs;

namespace Application.Interfaces.IHandler
{
    public interface IGetSessionAndMetricsToChartHandler
    {
        public Task<MetricsToChartDto> HandleAsync(int patientId, int professionalId, CancellationToken ct = default);
    }
}
