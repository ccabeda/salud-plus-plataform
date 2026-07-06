using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IHandler
{
    public interface IGetNextAppointmentByPatientHandler
    {
        Task<Appointment?> GetNextByPatientIdAsync(int patientId, CancellationToken ct);
    }
}
