using Application.DTOs;

namespace Application.Interfaces;

public interface IMicroserviceAppointment
{
    Task<AppointmentPaymentDto> GetAppointmentForPaymentAsync(Guid appointmentId, int clinicId);
    Task MarkAppointmentAsPaidAsync(Guid appointmentId, DateTime paidAt, int clinicId);
}
