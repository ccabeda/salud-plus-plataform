using Application.DTOs;
using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.IQuery;
using Domain.Enums;
using Domain.Exceptions;

namespace Application.UseCases.Sessions.Handlers
{
    public class GetSessionAndMetricsToChartHandler : IGetSessionAndMetricsToChartHandler
    {
        private readonly IRepositorySessionQuery _repositorySessionQuery;
        private readonly IRepositoryMetricsQuery _repositoryMetricsQuery;
        private readonly IRepositoryAppointmentQuery _repositoryAppointmentQuery;
        public GetSessionAndMetricsToChartHandler(
            IRepositorySessionQuery repositorySessionQuery,
            IRepositoryMetricsQuery repositoryMetricsQuery,
            IRepositoryAppointmentQuery repositoryAppointmentQuery)
        {
            _repositorySessionQuery = repositorySessionQuery;
            _repositoryMetricsQuery = repositoryMetricsQuery;
            _repositoryAppointmentQuery = repositoryAppointmentQuery;
        }

        public async Task<MetricsToChartDto> HandleAsync(int patientId, int professionalId, CancellationToken ct)
        {
            var exist = await _repositoryAppointmentQuery.ExistAppointmentByPatientAndProfessionalIdsAsync(patientId, professionalId, ct);

            if (!exist)
                throw new NotFoundException($"El paciente con id : {patientId} no tiene turnos con el profesional de id : {professionalId}");

            var discipline = await _repositorySessionQuery.GetSessionDisciplineByProfessionalId(professionalId, ct);

            var metricsToChart = discipline switch
            {
                SessionEnums.Disciplines.Kinesiology => await HandleKinesiologySession(patientId, professionalId, ct),
                SessionEnums.Disciplines.OccupationalTherapy => await HandleOccupationalSession(patientId, professionalId, ct),
                SessionEnums.Disciplines.Psychology => await HandlePsychologySession(patientId, professionalId, ct),
                SessionEnums.Disciplines.SpeechTherapy => await HandleSpeechSession(patientId, professionalId, ct),
                _ => new List<SessionDto>()
            };

            bool isPatientWorseningAlert = false;

            if (metricsToChart.Count > 2)
            {
                var countWorsens = metricsToChart.TakeLast(3).Count(s => s.GeneralEvolution == SessionEnums.GeneralEvolution.Worsens);
                if (countWorsens == 3)
                    isPatientWorseningAlert = true;
            }

            return new MetricsToChartDto { Sessions = metricsToChart, IsPatientWorseningAlert = isPatientWorseningAlert };
        }

        
        private async Task<List<SessionDto>> HandleKinesiologySession(int patientId, int professionalId,CancellationToken ct) 
        {
            var metrics = await _repositoryMetricsQuery.GetKinesiologyMetricsWithSessionAndAppointmentAsync(patientId, professionalId, ct);

            if (metrics == null || !metrics.Any()) 
               return new List<SessionDto>();

            return metrics.Select(m => new SessionDto
            {
                Id = m.Session.Id,
                Result = m.Session.Result, 
                GeneralEvolution = m.Session.GeneralEvolution, 
                Observations = m.Session.Observations, 
                StartAt = m.Session.Appointment.StartAt,

                KinesiologyMetric = new KinesiologyMetricDto
                {
                    PainScale = m.PainScale, 
                    RangeOfMotion = m.RangeOfMotion, 
                    MuscleStrength = m.MuscleStrength, 
                    Gait = m.Gait, 
                    Edema = m.Edema, 
                    FunctionalTest = m.FunctionalTest, 
                    FunctionalTestResult = m.FunctionalTestResult 
                }
            }).ToList();
        }
        
        private async Task<List<SessionDto>> HandlePsychologySession(int patientId, int professionalId, CancellationToken ct)
        {
            var metrics = await _repositoryMetricsQuery.GetPsychologyMetricsWithSessionAndAppointmentAsync(patientId, professionalId, ct);

            if (metrics == null || !metrics.Any())
                return new List<SessionDto>();

            return metrics.Select(m => new SessionDto
            {
                Id = m.Id,
                Result = m.Session.Result,
                GeneralEvolution = m.Session.GeneralEvolution,
                Observations = m.Session.Observations,
                StartAt = m.Session.Appointment.StartAt,

                PsychologyMetric = new PsychologyMetricDto
                {
                    MoodScale = m.MoodScale,
                    AnxietyLevel = m.AnxietyLevel,
                    TaskCompletion = m.TaskCompletion
                }
            }).ToList();


        }

        private async Task<List<SessionDto>> HandleOccupationalSession(int patientId, int professionalId, CancellationToken ct)
        {
            var metrics = await _repositoryMetricsQuery.GetOccupationalMetricsWithSessionAndAppointmentAsync(patientId, professionalId, ct);

            if (metrics == null || !metrics.Any())
                return new List<SessionDto>();

            return metrics.Select(m => new SessionDto
            {
                Id = m.Id,
                Result = m.Session.Result,
                GeneralEvolution = m.Session.GeneralEvolution,
                Observations = m.Session.Observations,
                StartAt = m.Session.Appointment.StartAt,

                OccupationalMetric = new OccupationalMetricDto
                {
                    IndependenceScale = m.IndependenceScale,
                    FineMotorSkills = m.FineMotorSkills,
                    GrossMotorSkills = m.GrossMotorSkills,
                    Attention = m.Attention,
                    Memory = m.Memory,
                    Orientation = m.Orientation,
                }
            }).ToList();
        }

        private async Task<List<SessionDto>> HandleSpeechSession(int patientId, int professionalId, CancellationToken ct)
        {
            var metrics = await _repositoryMetricsQuery.GetSpeechMetricsWithSessionAndAppointmentAsync(patientId, professionalId, ct);

            if (metrics == null || !metrics.Any())
                return new List<SessionDto>();

            return metrics.Select(m => new SessionDto
            {
                Id = m.Id,
                Result = m.Session.Result,
                GeneralEvolution = m.Session.GeneralEvolution,
                Observations = m.Session.Observations,
                StartAt = m.Session.Appointment.StartAt,

                SpeechMetric = new SpeechMetricDto
                {
                    SpeechIntelligibility = m.SpeechIntelligibility,
                    Fluency = m.Fluency,
                    VocalPitch = m.VocalPitch,
                    SpeechRate = m.SpeechRate,
                    AuditoryComprehension = m.AuditoryComprehension,
                }
            }).ToList();
        }

    }
}
