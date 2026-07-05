using Application.Interfaces.IHandler;
using Application.UseCases._Session.Commands;
using Application.UseCases._Session.Handlers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.BackgroundJobs
{
    public class CheckWorseningBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly CheckPatientWorseningQueue _queue;

        public CheckWorseningBackgroundService(IServiceProvider serviceProvider, CheckPatientWorseningQueue queue)
        {
            _serviceProvider = serviceProvider;
            _queue = queue;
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
                catch (Exception e) 
                {
                    Console.WriteLine($"Error prosesando el checkeo de empeoramiento: {e.Message}");
                }
            }
        }
    }
}
