using Application.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IHandler
{
    public interface IGetTodayAppointmentsByProfessionalHandler
    {
        Task<List<AppointmentTodayDto>> GetTodayByProfessionalIdAsync(int professionalId, CancellationToken ct);
    }
}
