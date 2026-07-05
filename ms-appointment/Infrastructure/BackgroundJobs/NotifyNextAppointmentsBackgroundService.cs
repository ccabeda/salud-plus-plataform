using Application.Interfaces.IHandler;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.BackgroundJobs
{
    public class NotifyNextAppointmentsBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public NotifyNextAppointmentsBackgroundService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _serviceProvider.CreateScope();

                var handler = scope.ServiceProvider
                    .GetRequiredService<INextAppointmentMessagesHandler>();

                await handler.HandleAsync(stoppingToken);

                await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
            }
            
        }
    }
}
