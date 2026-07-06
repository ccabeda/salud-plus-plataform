using Application.DTOs;
using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IHandler
{
    public interface IGetAppointmentsByPatientAndDisciplineHandler
    {
        Task<List<AppointmentDto>> GetAppointmentsAsync(int patientId, SessionEnums.Disciplines discipline, CancellationToken ct);
    }
}
