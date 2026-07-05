using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.IQuery;
using Domain.Entities;

namespace Application.UseCases._Appointment.Handlers
{
    public class GetActiveAppointmentsByProfessionalHandler : IGetActiveAppointmentsByProfessionalHandler
    {
        private readonly IRepositoryAppointmentQuery _repository;

        public GetActiveAppointmentsByProfessionalHandler(IRepositoryAppointmentQuery repository)
        {
            _repository = repository;
        }

        public async Task<List<Appointment>> GetActiveByProfessionalIdAsync(int professionalId, CancellationToken ct)
        {
            if (professionalId <= 0)
            {
                throw new ArgumentException("El id del profesional debe ser mayor a cero.");
            }

            return await _repository.GetActiveByProfessionalIdAsync(professionalId, ct);
        }

        public async Task<bool> HasAnyByProfessionalIdAsync(int professionalId, CancellationToken ct)
        {
            if (professionalId <= 0)
            {
                throw new ArgumentException("El id del profesional debe ser mayor a cero.");
            }

            return await _repository.HasAnyByProfessionalIdAsync(professionalId, ct);
        }
    }
}
