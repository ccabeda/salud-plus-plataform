using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IService;
using Application.UseCases.Sessions.Commands;
using Application.UseCases.Sessions.Services;
using Domain.Entities;
using Domain.Enums;

namespace Application.UseCases.Sessions.Handlers
{
    public class CreateSpeechSessionHandler : ICreateSpeechSessionHandler
    {
        private readonly IRepositorySessionCommand _sessionRepository;
        private readonly IRepositoryMetricCommand _metricRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly CheckPatientWorseningQueue _queue;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly ISessionCreationService _sessionCreationService;

        public CreateSpeechSessionHandler(
            IRepositorySessionCommand sessionRepository,
            IRepositoryMetricCommand metricRepository,
            IUnitOfWork unitOfWork,
            CheckPatientWorseningQueue queue,
            IDateTimeProvider dateTimeProvider,
            ISessionCreationService sessionCreationService)
        {
            _sessionRepository = sessionRepository;
            _metricRepository = metricRepository;
            _unitOfWork = unitOfWork;
            _queue = queue;
            _dateTimeProvider = dateTimeProvider;
            _sessionCreationService = sessionCreationService;
        }

        public async Task<(Guid, Guid)> HandleAsync(Guid appointmentId, CreateSpeechSessionCommand command, CancellationToken ct = default)
        {
            var today = _dateTimeProvider.UtcNow.Date;
            await _sessionCreationService.ValidateAppointmentForSessionAsync(appointmentId, today, ct);

            await _unitOfWork.BeginTransactionAsync(ct);

            try
            {
                var sessionId = await _sessionCreationService.CreateSessionAsync(
                    appointmentId,
                    command,
                    SessionEnums.Disciplines.SpeechTherapy,
                    ct);

                var metric = new SpeechTherapyMetric
                {
                    SessionId = sessionId,
                    SpeechIntelligibility = command.SpeechIntelligibility,
                    Fluency = command.Fluency,
                    VocalPitch = command.VocalPitch,
                    SpeechRate = command.SpeechRate,
                    AuditoryComprehension = command.AuditoryComprehension,
                };

                var metricId = await _metricRepository.InsertSpeechMetricAsync(metric, ct);

                await _sessionCreationService.SaveAttachedFilesAsync(sessionId, command.AttachedFiles, ct);

                await _unitOfWork.CommitTransactionAsync(ct);
                await _queue.AddCheckAsync(new CheckPatientEvolutionCommand { AppointmentId = appointmentId });

                return (sessionId, metricId);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(ct);
                throw;
            }
        }
    }
}
