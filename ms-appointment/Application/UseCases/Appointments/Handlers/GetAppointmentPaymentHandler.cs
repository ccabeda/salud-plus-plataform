using Application.DTOs;
using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.IQuery;
using Application.Interfaces.IService;
using OfficeOpenXml.FormulaParsing.LexicalAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Appointments.Handlers
{
    public class GetAppointmentPaymentHandler : IGetAppointmentPaymentHandler
    {
        private readonly IRepositoryAppointmentQuery _appointmentQueryRepository;
        private readonly IMicroserviceUser _microserviceUser;

        public GetAppointmentPaymentHandler(
            IRepositoryAppointmentQuery appointmentQueryRepository,
            IMicroserviceUser microserviceUser)
        {
            _appointmentQueryRepository = appointmentQueryRepository;
            _microserviceUser = microserviceUser;
        }
        public async Task<AppointmentPaymentDto> HandleAsync(Guid appointmentId, string token, CancellationToken ct)
        {
            if (appointmentId == Guid.Empty)
                throw new ArgumentException("El id del turno es inválido.");

            var appointment = await _appointmentQueryRepository.GetByIdAsync(appointmentId, ct);

            if (appointment is null)
                throw new KeyNotFoundException("El turno no existe.");

            if (appointment.IsSpecialAppointment)
                throw new ArgumentException("Un turno especial no se puede pagar.");

            if (appointment.IsPaid)
                throw new ArgumentException("El turno ya fue pagado.");

            var price = await _microserviceUser
                .GetSpecialityPriceByProfessionalIdAsync(appointment.ProfessionalId, token);

            var discount = CalculateDiscount(appointment.Free, appointment.PatientLevel);

            return new AppointmentPaymentDto
            {                            
                AppointmentId = appointment.Id,
                PatientId = appointment.PatientId,
                ProfessionalId = appointment.ProfessionalId,
                StartAt = appointment.StartAt,
                EndAt = appointment.EndAt,
                Price = price,
                PatientLevel = appointment.PatientLevel,
                IsFree = appointment.Free,
                Discount = discount
            };
        }
        private static int CalculateDiscount(bool isFree, string patientLevel)
        {
            if (isFree)
                return 100;

            switch (patientLevel)
            {
                case "Bronze":
                    return 0;

                case "Silver":
                    return 5;

                case "Gold":
                    return 10;

                case "Platinum":
                    return 15;

                default:
                    return 0;
            }
        }
    }
}
