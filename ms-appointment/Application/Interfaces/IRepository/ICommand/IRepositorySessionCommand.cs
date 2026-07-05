using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IRepository.ICommand
{
    public interface IRepositorySessionCommand
    {
        public Task<bool> ExistSessionWithAppointmentId(Guid appointmentId, CancellationToken ct = default);
        public Task<Guid> InsertSessionAsync(Session session, CancellationToken ct = default);
        public Task PatchSessionsAsync(List<Guid> sessions, CancellationToken ct = default);
    }
}
