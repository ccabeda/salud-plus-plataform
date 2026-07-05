
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;

namespace Application.Interfaces
{
    public interface IMicroserviceAppointment
    {
        Task<AppointmentPaymentDto> GetAppointmentForPaymentAsync(Guid appointmentId, int clinicId = 1);
        Task MarkAppointmentAsPaidAsync(Guid appointmentId, DateTime paidAt, int clinicId = 1);

    }
}
