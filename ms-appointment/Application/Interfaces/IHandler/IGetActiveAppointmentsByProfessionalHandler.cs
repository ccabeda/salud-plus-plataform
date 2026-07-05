using Domain.Entities;

namespace Application.Interfaces.IHandler
{
    public interface IGetActiveAppointmentsByProfessionalHandler
    {
        Task<List<Appointment>> GetActiveByProfessionalIdAsync(int professionalId, CancellationToken ct);
        Task<bool> HasAnyByProfessionalIdAsync(int professionalId, CancellationToken ct);
    }
}
