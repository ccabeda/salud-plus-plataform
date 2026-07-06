using Application.Interfaces.IService;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services;

public class ConfigurationClinicContext : IClinicContext
{
    public ConfigurationClinicContext(IConfiguration configuration)
    {
        ClinicId = configuration.GetValue<int?>("InternalServicesAuth:ClinicId")
            ?? throw new InvalidOperationException("InternalServicesAuth:ClinicId no esta configurado.");

        if (ClinicId <= 0)
        {
            throw new InvalidOperationException("InternalServicesAuth:ClinicId debe ser mayor a cero.");
        }
    }

    public int ClinicId { get; }
}
