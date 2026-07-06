using Application.Interfaces.IHandler;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Infrastructure.BackgroundJobs
{
    public class MotivationalMessagesBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public MotivationalMessagesBackgroundService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
          
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _serviceProvider.CreateScope();

                var handler = scope.ServiceProvider
                    .GetRequiredService<IMotivationalMessagesHandler>();

                await handler.HandleAsync(stoppingToken);

                await Task.Delay(TimeSpan.FromHours(6), stoppingToken);
            }
            
        }
    }
}