using Application.Interfaces.IHandler;
using Application.UseCases.Sessions.Commands;
using Application.UseCases.Sessions.Handlers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.BackgroundJobs
{
    public class CheckWorseningBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly CheckPatientWorseningQueue _queue;
        private readonly ILogger<CheckWorseningBackgroundService> _logger;

        public CheckWorseningBackgroundService(
            IServiceProvider serviceProvider,
            CheckPatientWorseningQueue queue,
            ILogger<CheckWorseningBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _queue = queue;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await foreach (var checkPatient in _queue.ReadAllQueue(stoppingToken))
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var checkHandler = scope.ServiceProvider.GetRequiredService<ICheckPatientEvolutionHandler>();

                    await checkHandler.HandleAsync(new CheckPatientEvolutionCommand { AppointmentId = checkPatient.AppointmentId });
                }
                catch (Exception ex) 
                {
                    _logger.LogError(ex, "Error procesando el chequeo de empeoramiento del paciente.");
                }
            }
        }
    }
}
