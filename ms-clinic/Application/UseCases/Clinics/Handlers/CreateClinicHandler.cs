using Application.Interfaces;
using Application.UseCases.Clinics.Commands;
using Domain.Entities;

namespace Application.UseCases.Clinics.Handlers
{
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
            if (string.IsNullOrWhiteSpace(command.Name))
                throw new ArgumentException("El nombre de la clinica es obligatorio y no puede estar vacio.");
            if (command.Name.Length > 150)
                throw new ArgumentException("El nombre de la clinica no puede superar los 150 caracteres.");
            if (string.IsNullOrWhiteSpace(command.Venue))
                throw new ArgumentException("La direccion de la clinica es obligatoria.");
            if (command.Venue.Length > 250)
                throw new ArgumentException("La direccion de la clinica no puede superar los 250 caracteres.");
            if (string.IsNullOrWhiteSpace(command.PhoneNumber))
                throw new ArgumentException("El numero de telefono es obligatorio.");
            if (command.PhoneNumber.Length > 20)
                throw new ArgumentException("El numero de telefono no puede superar los 20 caracteres.");
            if (!command.PhoneNumber.All(c => char.IsDigit(c) || c == '+'))
                throw new ArgumentException("El formato del telefono no es valido. Solo se permiten numeros y el signo '+'.");
            if (command.AdminId <= 0)
                throw new ArgumentException("El ID del administrador asociado debe ser un numero positivo.");

            var newClinic = new Clinic
            {
                Name = command.Name,
                Venue = command.Venue,
                PhoneNumber = command.PhoneNumber,
                AdminId = command.AdminId
            };

            await _clinicRepository.AddAsync(newClinic, ct);

            var clinicId = newClinic.Id;

            var normalizedName = command.Name.ToLowerInvariant().Replace(" ", "-");
            var appointmentEmail = $"appointment.{normalizedName}@salud.com";
            var historyEmail = $"history.{normalizedName}@salud.com";
            var password = Guid.NewGuid().ToString("N")[..12];

            try
            {
                await _microserviceUser.CreateServiceAccountAsync(
                    appointmentEmail, password, "ClinicWorker", clinicId);

                await _microserviceUser.CreateServiceAccountAsync(
                    historyEmail, password, "ClinicWorker", clinicId);
            }
            catch
            {
            }

            return clinicId;
        }
    }
}
