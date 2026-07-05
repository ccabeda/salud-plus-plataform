using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Leemos la cadena de conexión desde el appsettings.json
            var connectionString = configuration.GetConnectionString("Connection");

            // Registramos el AppDbContext usando SQL Server
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(connectionString, b =>
                    b.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));
            // Esto último le dice a EF que guarde las migraciones dentro de Infraestructura

            return services;
        }
    }



}
