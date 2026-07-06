using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Infrastructure.BackgroundJobs;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Infrastructure.Services.Microservices;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        services.AddScoped<IExerciseRepository, ExerciseRepository>();
        services.AddScoped<IMedicalHistoryRepository, MedicalHistoryRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IPdfReportService, PdfReportService>();
        services.AddScoped<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddHttpClient<IServiceTokenProvider, ServiceTokenProvider>();
        services.AddHttpClient<IPatientService, PatientService>();
        services.AddHttpClient<IHistoryUserClient, HistoryUserClient>();
        services.AddHttpClient<IHistoryAppointmentClient, HistoryAppointmentClient>();
        services.AddScoped<IExerciseAssignmentService, ExerciseAssignmentService>();
        services.AddHostedService<AssignExerciseBackgroundJob>();

        return services;
    }
}
