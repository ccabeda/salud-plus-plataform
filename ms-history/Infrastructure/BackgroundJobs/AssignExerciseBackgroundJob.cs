using Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.BackgroundJobs;

public class AssignExerciseBackgroundJob : BackgroundService
{
    private static readonly TimeSpan ExecutionInterval = TimeSpan.FromHours(4);

    private readonly ILogger<AssignExerciseBackgroundJob> _logger;
    private readonly IServiceProvider _serviceProvider;

    public AssignExerciseBackgroundJob(
        ILogger<AssignExerciseBackgroundJob> logger,
        IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("AssignExerciseBackgroundJob iniciado.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var assignmentService = scope.ServiceProvider.GetRequiredService<IExerciseAssignmentService>();
                await assignmentService.AssignExercisesAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error ocurrido en el background job de asignación de ejercicios.");
            }

            await Task.Delay(ExecutionInterval, stoppingToken);
        }
    }
}
