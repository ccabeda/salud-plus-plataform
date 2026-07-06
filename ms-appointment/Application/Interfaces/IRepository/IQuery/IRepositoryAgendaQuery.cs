using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IRepository.IQuery
{
    public interface IRepositoryAgendaQuery
    {
        Task<List<AgendaDto>> GetAgendaTotalAsync(CancellationToken ct);
        Task<List<AgendaDto>> GetByProfessionalIdAsync(int professionalId, CancellationToken ct);
        Task<bool> ProfessionalWorksAtAsync(int professionalId, DateTime startAt, DateTime endAt, CancellationToken ct);
        Task<bool> ExistsOverlappingAgendaAsync(int professionalId, Domain.Enums.WeekDays weekDay, TimeOnly startHour, TimeOnly endHour, CancellationToken ct);
    }
}
