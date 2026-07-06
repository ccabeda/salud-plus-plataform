using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IHandler
{
    public interface IGetActiveAppointmentsByPatientHandler
    {
        Task<List<Appointment>> GetActiveByPatientIdAsync(int patientId, CancellationToken ct);
        Task<bool> HasAnyByPatientIdAsync(int patientId, CancellationToken ct);
    }
}
