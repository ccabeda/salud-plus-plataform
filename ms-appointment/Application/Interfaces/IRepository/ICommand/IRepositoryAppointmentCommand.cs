using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IRepository.ICommand
{
    public interface IRepositoryAppointmentCommand
    {
        Task<Guid> Add(Appointment appointment, CancellationToken cancellationToken = default);
        void Update(Appointment appointment);
        void Delete(Appointment appointment);
        Task Save(CancellationToken cancellationToken = default);
        public Task<(int appointmentsBefore, int appointmentsAfter)> MarkTodayAppointmentsAsAssistedByPatientId(int patientId, CancellationToken ct = default);
        public Task MarkAppointmentsAsChecked(List<Guid> appointments, CancellationToken ct);
    }
}
