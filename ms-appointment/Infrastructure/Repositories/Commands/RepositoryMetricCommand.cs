using Application.Interfaces.IRepository.ICommand;
using Domain.Entities;
using Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.Commands
{
    public class RepositoryMetricCommand : IRepositoryMetricCommand
    {
        private readonly AppDbContext _context;

        public RepositoryMetricCommand(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> InsertKinesiologyMetricAsync(KinesiologyMetric metric, CancellationToken ct = default) 
        {
            await _context.KinesiologyMetrics.AddAsync(metric, ct);
            await _context.SaveChangesAsync(ct);
            return metric.Id;
        }

        public async Task<Guid> InsertOccupationalMetricAsync(OccupationalTherapyMetric metric, CancellationToken ct = default)
        {
            await _context.OccupationalTherapyMetrics.AddAsync(metric, ct);
            await _context.SaveChangesAsync(ct);
            return metric.Id;
        }

        public async Task<Guid> InsertPsychologyMetricAsync(PsychologyMetric metric, CancellationToken ct = default)
        {
            await _context.PsychologyMetrics.AddAsync(metric, ct);
            await _context.SaveChangesAsync(ct);
            return metric.Id;
        }

        public async Task<Guid> InsertSpeechMetricAsync(SpeechTherapyMetric metric, CancellationToken ct = default)
        {
            await _context.SpeechTherapyMetrics.AddAsync(metric, ct);
            await _context.SaveChangesAsync(ct);
            return metric.Id;
        }
    }
}
