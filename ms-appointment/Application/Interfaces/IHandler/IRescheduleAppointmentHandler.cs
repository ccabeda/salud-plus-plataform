using Application.UseCases._Appointment.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IHandler
{
    public interface IRescheduleAppointmentHandler
    {
        Task RescheduleAsync(RescheduleAppointmentCommand command, CancellationToken ct = default);
    }
}
