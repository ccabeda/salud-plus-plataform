using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IHandler
{
    public interface IGetAgendaByProfessionalIdHandler
    {
        Task<List<AgendaDto>> GetByProfessionalIdAsync(int professionalId, CancellationToken ct);
    }
}
