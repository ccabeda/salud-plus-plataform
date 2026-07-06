using Application.Interfaces;
using Application.UseCases.Clinics.Commands;
using Domain.Entities;

namespace Application.UseCases.Clinics.Handlers;

public class CreateClinicHandler : ICreateClinicHandler
{
    private readonly IClinicRepository _clinicRepository;
    private readonly IMicroserviceUser _microserviceUser;

    public CreateClinicHandler(IClinicRepository clinicRepository, IMicroserviceUser microserviceUser)
    {
        _clinicRepository = clinicRepository;
        _microserviceUser = microserviceUser;
    }

    public async Task<int> HandleAsync(CreateClinicCommand command, CancellationToken ct = default)
    {
        Validate(command);

        var clinic = new Clinic
        {
            Name = command.Name,
            Venue = command.Venue,
            PhoneNumber = command.PhoneNumber!
        };

        await _clinicRepository.AddAsync(clinic, ct);
        await _clinicRepository.AddClinicAdminsAsync(clinic.Id, command.AdminIds, ct);

        await CreateClinicServiceAccountsAsync(clinic, ct);

        return clinic.Id;
    }

    private static void Validate(CreateClinicCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Name))
        {
            throw new ArgumentException("El nombre de la clínica es obligatorio y no puede estar vacío.");
        }

        if (command.Name.Length > 150)
        {
            throw new ArgumentException("El nombre de la clínica no puede superar los 150 caracteres.");
        }

        if (string.IsNullOrWhiteSpace(command.Venue))
        {
            throw new ArgumentException("La dirección de la clínica es obligatoria.");
        }

        if (command.Venue.Length > 250)
        {
            throw new ArgumentException("La dirección de la clínica no puede superar los 250 caracteres.");
        }

        if (string.IsNullOrWhiteSpace(command.PhoneNumber))
        {
            throw new ArgumentException("El número de teléfono es obligatorio.");
        }

        if (command.PhoneNumber.Length > 20)
        {
            throw new ArgumentException("El número de teléfono no puede superar los 20 caracteres.");
        }

        if (!command.PhoneNumber.All(c => char.IsDigit(c) || c == '+'))
        {
            throw new ArgumentException("El formato del teléfono no es válido. Solo se permiten números y el signo '+'.");
        }

        if (command.AdminIds.Count == 0 || command.AdminIds.Any(adminId => adminId <= 0))
        {
            throw new ArgumentException("La clínica debe tener al menos un administrador válido.");
        }
    }

    private async Task CreateClinicServiceAccountsAsync(Clinic clinic, CancellationToken ct)
    {
        var normalizedName = clinic.Name.ToLowerInvariant().Replace(" ", "-");
        var appointmentEmail = $"appointment.{normalizedName}@salud.com";
        var historyEmail = $"history.{normalizedName}@salud.com";
        var password = Guid.NewGuid().ToString("N")[..12];

        try
        {
            await _microserviceUser.CreateServiceAccountAsync(
                appointmentEmail, password, "ClinicWorker", clinic.Id);

            await _microserviceUser.CreateServiceAccountAsync(
                historyEmail, password, "ClinicWorker", clinic.Id);
        }
        catch
        {
        }
    }
}
