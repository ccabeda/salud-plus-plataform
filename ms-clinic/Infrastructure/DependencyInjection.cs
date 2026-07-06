using Application.Interfaces;
using Infrastructure.BackgroundJobs;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Infrastructure.Services.Email;
using Infrastructure.Services.Excel;
using Infrastructure.Services.Microservices;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Connection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("La connection string de MS-Clinic no está configurada.");
        }

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString, builder =>
                builder.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IClinicRepository, ClinicRepository>();
        services.AddScoped<IClinicMedicineRepository, ClinicMedicineRepository>();
        services.AddScoped<IMedicineRepository, MedicineRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();

        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IExcelReportService, ExcelReportService>();

        services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));
        services.Configure<ServiceAuthSettings>(configuration.GetSection("ServiceAuth"));

        services.AddHttpClient();
        services.AddHttpClient<IServiceTokenProvider, ServiceTokenProvider>();
        services.AddHttpClient<IMicroserviceUser, MicroserviceUser>();
        services.AddHttpClient<IMicroserviceHistory, MicroserviceHistory>();
        services.AddHttpClient<IMicroserviceAppointment, MicroserviceAppointment>();
        services.AddHostedService<ExpiredMedicineBackground>();

        return services;
    }
}
