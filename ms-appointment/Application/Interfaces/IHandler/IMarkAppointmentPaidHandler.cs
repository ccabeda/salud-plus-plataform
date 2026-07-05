using System;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Interfaces.IHandler
{
    public interface IMarkAppointmentPaidHandler
    {
        Task MarkPaidAsync(Guid appointmentId, DateTime? paidAt, CancellationToken ct);
    }
}
