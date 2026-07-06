using Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.BackgroundJobs;

public class ExpiredMedicineBackground : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<ExpiredMedicineBackground> _logger;
    private readonly string _userHealthUrl;
    private readonly bool _enabled;
    private readonly TimeSpan _interval;
    private readonly TimeSpan _startupDelay;
    private readonly TimeSpan _dependencyRetryDelay;

    public ExpiredMedicineBackground(
        IServiceProvider serviceProvider,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<ExpiredMedicineBackground> logger)
    {
        _serviceProvider = serviceProvider;
        _httpClientFactory = httpClientFactory;
        _logger = logger;

        _enabled = configuration.GetValue("BackgroundJobs:ExpiredMedicine:Enabled", true);
        _interval = TimeSpan.FromDays(Math.Max(1, configuration.GetValue("BackgroundJobs:ExpiredMedicine:IntervalDays", 7)));
        _startupDelay = TimeSpan.FromSeconds(Math.Max(0, configuration.GetValue("BackgroundJobs:ExpiredMedicine:StartupDelaySeconds", 10)));
        _dependencyRetryDelay = TimeSpan.FromSeconds(Math.Max(1, configuration.GetValue("BackgroundJobs:ExpiredMedicine:DependencyRetrySeconds", 2)));

        var userBaseUrl = configuration["ExternalServices:UserBaseUrl"]
            ?? throw new InvalidOperationException("ExternalServices:UserBaseUrl no está configurado.");
        var userHealthPath = configuration["BackgroundJobs:ExpiredMedicine:UserHealthPath"] ?? "/health";

        _userHealthUrl = $"{userBaseUrl.TrimEnd('/')}/{userHealthPath.TrimStart('/')}";
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_enabled)
        {
            _logger.LogInformation("Background job de medicamentos vencidos deshabilitado por configuración.");
            return;
        }

        try
        {
            if (_startupDelay > TimeSpan.Zero)
            {
                await Task.Delay(_startupDelay, stoppingToken);
            }

            await WaitForUserServiceAsync(stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                await RunNotificationCycleAsync(stoppingToken);
                await Task.Delay(_interval, stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Background job de medicamentos vencidos detenido.");
        }
    }

    private async Task RunNotificationCycleAsync(CancellationToken stoppingToken)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var handler = scope.ServiceProvider.GetRequiredService<IExpiredMedicineNotificationHandler>();

            await handler.NotifyExpiredMedicinesAsync(stoppingToken);

            _logger.LogInformation("Background job de medicamentos vencidos ejecutado correctamente.");
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al ejecutar el background job de medicamentos vencidos.");
        }
    }

    private async Task WaitForUserServiceAsync(CancellationToken stoppingToken)
    {
        var client = _httpClientFactory.CreateClient();

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var response = await client.GetAsync(_userHealthUrl, stoppingToken);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("MS-User disponible para el background job de medicamentos vencidos.");
                    return;
                }

                _logger.LogWarning(
                    "MS-User respondió {StatusCode} en {Url}. Reintentando en {DelaySeconds} segundos.",
                    (int)response.StatusCode,
                    _userHealthUrl,
                    _dependencyRetryDelay.TotalSeconds);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "No se pudo conectar con MS-User en {Url}. Reintentando en {DelaySeconds} segundos.",
                    _userHealthUrl,
                    _dependencyRetryDelay.TotalSeconds);
            }

            await Task.Delay(_dependencyRetryDelay, stoppingToken);
        }
    }
}
