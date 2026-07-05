using Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Infrastructure.BackgroundJobs
{
    public class ExpiredMedicineBackground : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public ExpiredMedicineBackground(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Espera hasta que MS User esté disponible
            await WaitForUserService(stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();

                    var handler = scope.ServiceProvider
                        .GetRequiredService<IExpiredMedicineNotificationHandler>();

                    await handler.NotifyExpiredMedicinesAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error en background service: {ex.Message}");
                }

                await Task.Delay(TimeSpan.FromDays(7), stoppingToken);
            }
        }

        private async Task WaitForUserService(CancellationToken ct)
        {
            using var client = new HttpClient();

            var url = "https://localhost:7002/swagger/index.html";

            while (!ct.IsCancellationRequested)
            {
                try
                {
                    var response = await client.GetAsync(url, ct);

                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("MS-User disponible ✔");
                        return;
                    }
                }
                catch
                {
                    Console.WriteLine("Esperando MS-User...");
                }

                await Task.Delay(2000, ct);
            }
        }
    }
}