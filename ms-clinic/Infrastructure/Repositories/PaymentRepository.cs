using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly AppDbContext _context;

        public PaymentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> AddPaymentAsync(
            Payment payment,
            CancellationToken ct = default)
        {
            await _context.Payments.AddAsync(payment, ct);
            await _context.SaveChangesAsync(ct);

            return payment.Id;
        }

        public async Task<bool> ExistsByAppointmentIdAsync(
            Guid appointmentId,
            CancellationToken ct = default)
        {
            return await _context.Payments
                .AsNoTracking()
                .AnyAsync(p => p.AppointmentId == appointmentId, ct);
        }


        // GET - ingresos mensuales
        public async Task<List<Payment>> GetByClinicAndDateAsync(
            int clinicId,
            int month,
            int year,
            CancellationToken ct)
        {
            return await _context.Payments
                .Where(p =>
                    p.ClinicId == clinicId &&
                    p.CreatedAt.Month == month &&
                    p.CreatedAt.Year == year)
                .ToListAsync(ct);
        }

    }
}
