using Application.Interfaces;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.Interfaces.IServices;
using Application.Interfaces.Services;
using Domain.Entities;
using Infrastructure.Authentication;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Infrastructure.Repositories.Command;
using Infrastructure.Repositories.Query;
using Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Connection")
            ?? throw new InvalidOperationException("ConnectionStrings:Connection no está configurado.");

        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        services.AddDataProtection();
        services
            .AddIdentityCore<User>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 4;
            })
            .AddRoles<IdentityRole<int>>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IRepositoryProfessionalCommand, RepositoryProfessionalCommand>();
        services.AddScoped<IRepositoryProfessionalQuery, RepositoryProfessionalQuery>();
        services.AddScoped<IRepositoryPatientCommand, RepositoryPatientCommand>();
        services.AddScoped<IRepositoryPatientQuery, RepositoryPatientQuery>();
        services.AddScoped<IRepositoryDisciplineCommand, RepositoryDisciplineCommand>();
        services.AddScoped<IRepositorySpecialityCommand, RepositorySpecialityCommand>();
        services.AddScoped<IRepositoryDisciplineQuery, RepositoryDisciplineQuery>();
        services.AddScoped<IRepositorySpecialityQuery, RepositorySpecialityQuery>();
        services.AddScoped<IRepositoryUserQuery, RepositoryUserQuery>();
        services.AddHttpContextAccessor();
        services.AddHttpClient<IProfessionalAgendaService, ProfessionalAgendaService>();
        services.AddHttpClient<IProfessionalAppointmentService, ProfessionalAppointmentService>();
        services.AddHttpClient<IAuditLogService, AuditLogService>();
        services.AddScoped<IJwtProvider, JwtProvider>();

        return services;
    }
}
