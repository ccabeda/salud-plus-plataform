using Application.DTOs;
using Application.UseCases.Appointments.Queries;
using Domain.Enums;

namespace Application.Interfaces.IHandler
{
    public interface IGetAllActiveAppointmentsByDisciplineHandler
    {
        public Task<List<List<AppointmentsOfWeek>>> HandleAsync(DisciplinesEnums discipline, GetActiveAppointmentsByDisciplineQuery query, CancellationToken ct = default);
    }
}
