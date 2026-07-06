using Application.Interfaces.IRepository;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.Interfaces.IService;
using Infrastructure.BackgroundJobs;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Infrastructure.Repositories.Commands;
using Infrastructure.Repositories.Queries;
using Infrastructure.Services;
using Infrastructure.Services.Email;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("Connection")));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IRepositoryAgendaCommand, RepositoryAgendaCommand>();
        services.AddScoped<IRepositoryAgendaQuery, RepositoryAgendaQuery>();
        services.AddScoped<IRepositoryAppointmentCommand, RepositoryAppointmentCommand>();
        services.AddScoped<IRepositoryAppointmentQuery, RepositoryAppointmentQuery>();
        services.AddScoped<IRepositorySessionCommand, RepositorySessionCommand>();
        services.AddScoped<IRepositoryMetricCommand, RepositoryMetricCommand>();
        services.AddScoped<IRepositorySessionQuery, RepositorySessionQuery>();
        services.AddScoped<IRepositoryMetricsQuery, RepositoryMetricsQuery>();
        services.AddScoped<IRepositoryAttachedFilesCommand, RepositoryAttachedFilesCommand>();
        services.AddScoped<IRepositoryAttachedFileQuery, RepositoryAttachedFileQuery>();

        services.AddHttpContextAccessor();
        services.AddHttpClient<IMicroserviceUser, MicroserviceUser>();
        services.AddHttpClient<IMicroserviceHistory, MicroserviceHistory>();
        services.AddHttpClient<IWhatsAppService, WhatsAppService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddSingleton<IClinicContext, ConfigurationClinicContext>();

        services.Configure<HostOptions>(options =>
        {
            options.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore;
        });

        services.AddHostedService<CheckWorseningBackgroundService>();
        services.AddHostedService<NotifyNextAppointmentsBackgroundService>();
        services.AddHostedService<MotivationalMessagesBackgroundService>();
        services.AddHostedService<AbsenceAlertBackgroundService>();

        return services;
    }
}
