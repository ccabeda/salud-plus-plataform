using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IRepository.ICommand
{
    public interface IRepositoryMetricCommand
    {
        public Task<Guid> InsertKinesiologyMetricAsync(KinesiologyMetric metric, CancellationToken ct = default);
        public Task<Guid> InsertOccupationalMetricAsync(OccupationalTherapyMetric metric, CancellationToken ct = default);
        public Task<Guid> InsertPsychologyMetricAsync(PsychologyMetric metric, CancellationToken ct = default);
        public Task<Guid> InsertSpeechMetricAsync(SpeechTherapyMetric metric, CancellationToken ct = default);
    }
}
