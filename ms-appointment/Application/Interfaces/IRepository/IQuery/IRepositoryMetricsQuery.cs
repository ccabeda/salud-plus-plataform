using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IRepository.IQuery
{
    public interface IRepositoryMetricsQuery
    {
        public  Task<List<KinesiologyMetric>> GetKinesiologyMetricsWithSessionAndAppointmentAsync(int patientId, int professionalId, CancellationToken ct);
        public  Task<List<SpeechTherapyMetric>> GetSpeechMetricsWithSessionAndAppointmentAsync(int patientId, int professionalId, CancellationToken ct);
        public  Task<List<OccupationalTherapyMetric>> GetOccupationalMetricsWithSessionAndAppointmentAsync(int patientId, int professionalId, CancellationToken ct);
        public  Task<List<PsychologyMetric>> GetPsychologyMetricsWithSessionAndAppointmentAsync(int patientId, int professionalId, CancellationToken ct);
    }
}
