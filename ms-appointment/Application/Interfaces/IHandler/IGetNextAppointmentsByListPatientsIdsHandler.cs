using Application.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IHandler
{
    public interface IGetNextAppointmentsByListPatientsIdsHandler
    {
        public Task<List<NextAppointmentDto>> HandleAsync(List<int> patientIds, CancellationToken ct = default);
    }
}
