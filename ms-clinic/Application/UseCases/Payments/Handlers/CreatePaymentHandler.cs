using Application.DTOs;
using Application.Interfaces;
using Application.UseCases.Payments.Commands;
using Domain.Entities;

namespace Application.UseCases.Payments.Handlers
{
    public class CreatePaymentHandler : ICreatePaymentHandler
    {
        private readonly IPaymentRepository _repository;
        private readonly IMicroserviceAppointment _microserviceAppointment;
        private readonly IMicroserviceHistory _microserviceHistory;
        private readonly IUnitOfWork _unitOfWork;

        public CreatePaymentHandler(
            IPaymentRepository repository,
            IMicroserviceAppointment microserviceAppointment,
            IMicroserviceHistory microserviceHistory,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _microserviceAppointment = microserviceAppointment;
            _microserviceHistory = microserviceHistory;
            _unitOfWork = unitOfWork;
        }



        public async Task CreatePaymentAsync(CreatePaymentCommand command, CancellationToken ct)
        {
            // 1. Validación básica
            if (command.AppointmentAmount <= 0)
                throw new ArgumentException("Monto inválido.");

            if (await _repository.ExistsByAppointmentIdAsync(command.AppointmentId, ct))
                throw new InvalidOperationException("El turno ya tiene un pago registrado.");

            // 2. Traer datos ya calculados desde Appointment
            var appointment = await _microserviceAppointment
                .GetAppointmentForPaymentAsync(command.AppointmentId, command.ClinicId);

            if (appointment == null)
                throw new InvalidOperationException("Turno no encontrado.");

            // 3. USAR lo que YA decidió Appointment
            var level = appointment.PatientLevel;
            var isFree = appointment.Free;

            // ⚠️ IMPORTANTE:
            // Si Appointment es el dueño de la lógica,
            // Payment NO debería recalcular porcentaje

            var discount = isFree
                ? command.AppointmentAmount
                : command.AppointmentAmount * GetDiscountPercentage(level);

            var paidAmount = command.AppointmentAmount - discount;

            var payment = new Payment
            {
                PatientId = appointment.PatientId,
                ProfessionalId = appointment.ProfessionalId,
                ClinicId = command.ClinicId,
                AppointmentId = command.AppointmentId,
                AppointmentAmount = command.AppointmentAmount,
                Discount = discount,
                PaidAmount = paidAmount,
                CreatedAt = command.CreatedAt
            };

            await _unitOfWork.BeginTransactionAsync(ct);

            int paymentId;

            try
            {
                paymentId = await _repository.AddPaymentAsync(payment, ct);

                await _microserviceAppointment.MarkAppointmentAsPaidAsync(
                    command.AppointmentId,
                    command.CreatedAt,
                    command.ClinicId);

                await _unitOfWork.CommitTransactionAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(ct);
                throw;
            }

            var auditDto = new PaymentAuditDto
            {
                UserId = appointment.PatientId,
                Action = "PayAppointment",
                EntityType = "Payment",
                EntityId = paymentId.ToString(),
                Details = $"Level: {level}, Free: {isFree}, Amount: {command.AppointmentAmount}, Discount: {discount}, PaidAmount: {paidAmount}"
            };

            await _microserviceHistory.CreateAuditLogAsync(auditDto, command.ClinicId);
        }

        private decimal GetDiscountPercentage(string level)
        {
            return level switch
            {
                "Bronze" => 0m,
                "Silver" => 0.05m,
                "Gold" => 0.10m,
                "Platinum" => 0.15m,
                _ => 0m
            };
        }



    }
}
