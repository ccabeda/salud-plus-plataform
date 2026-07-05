using Application.DTOs;
using Application.UseCases._Appointment.Queries;
using Domain.Enum;

namespace Application.Interfaces.IHandler
{
    public interface IGetAllActiveAppointmentsByDisciplineHandler
    {
        public Task<List<List<AppointmentsOfWeek>>> HandleAsync(DisciplinesEnums discipline, GetActiveAppointmentsByDisciplineQuery query, CancellationToken ct = default);
    }
}
