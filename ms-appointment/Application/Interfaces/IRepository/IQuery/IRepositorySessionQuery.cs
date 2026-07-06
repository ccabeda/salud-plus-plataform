using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IRepository.IQuery
{
    public interface IRepositorySessionQuery
    {
        public Task<SessionEnums.Disciplines> GetSessionDisciplineByProfessionalId(int professionalId, CancellationToken ct);
        public Task<int> GetWorseCountInLastThreeSessionsAsync(int patientId);
        public Task<List<(int PatientId, Session? Session)>> GetLastSessionForAllPatientsAsync(CancellationToken ct);
    }
}
