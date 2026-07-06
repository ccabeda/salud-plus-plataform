using Domain.Entities;

namespace Application.Interfaces;

public interface IPaymentRepository
{
    Task<int> AddPaymentAsync(Payment payment, CancellationToken ct = default);
    Task<bool> ExistsByAppointmentIdAsync(Guid appointmentId, CancellationToken ct = default);
    Task<List<Payment>> GetByClinicAndDateAsync(int clinicId, int month, int year, CancellationToken ct);
}
