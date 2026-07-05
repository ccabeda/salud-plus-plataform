using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IHandler
{
    public interface IGetMonthlyProfessionalAppointmentsHandler
    {
        Task<List<ProfessionalMonthAppointmentsDto>> HandleAsync(int professionalId, int year, int month, CancellationToken ct);
    }
}
