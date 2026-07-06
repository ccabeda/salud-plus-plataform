using Application.Interfaces.IHandler;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Infrastructure.BackgroundJobs
{
    public class AbsenceAlertBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public AbsenceAlertBackgroundService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected async override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _serviceProvider.CreateScope();

                var handler = scope.ServiceProvider
                    .GetRequiredService<IGenerateAlertHandler>();

                await handler.HandleAsync(stoppingToken);

                await Task.Delay(TimeSpan.FromDays(7), stoppingToken);
            }
            
        }
    }
}
