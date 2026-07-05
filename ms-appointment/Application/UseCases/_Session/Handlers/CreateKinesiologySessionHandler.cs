using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases._Session.Commands;
using Domain.Entities;
using Domain.Enum;

namespace Application.UseCases._Session.Handlers
{
    public class CreateKinesiologySessionHandler : ICreateKinesiologySessionHandler
    {
        private readonly IRepositorySessionCommand _sessionRepository;
        private readonly IRepositoryMetricCommand _metricRepository;
        private readonly IRepositoryAppointmentQuery _appointmentRepository;
        private readonly IRepositoryAttachedFilesCommand _attachedFilesRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly CheckPatientWorseningQueue _queue;

        public CreateKinesiologySessionHandler(
            IRepositorySessionCommand sessionRepository,
            IRepositoryMetricCommand metricRepository,
            IRepositoryAppointmentQuery appointmentRepository,
            IRepositoryAttachedFilesCommand attachedFilesRepository,
            IUnitOfWork unitOfWork,
            CheckPatientWorseningQueue queue)
        {
            _sessionRepository = sessionRepository;
            _metricRepository = metricRepository;
            _appointmentRepository = appointmentRepository;
            _attachedFilesRepository = attachedFilesRepository;
            _unitOfWork = unitOfWork;
            _queue = queue;
        }

        public async Task<(Guid, Guid)> HandleAsync(Guid appointmentId, CreateKinesiologySessionCommand command, CancellationToken ct = default)
        {
            if (!await _appointmentRepository.ExistAppointmentById(appointmentId, ct))
                throw new KeyNotFoundException("No existe un turno con esa id");

            var today = DateTime.UtcNow.Date;
            if (!await _appointmentRepository.AppointmentIsActiveById(appointmentId, today, ct))
                throw new InvalidOperationException("El turno no es de hoy");

            if (!await _appointmentRepository.AppointmentAsistanceById(appointmentId, ct))
                throw new InvalidOperationException("El paciente aun no asiste al turno, no puede ingresar datos");

            if (await _sessionRepository.ExistSessionWithAppointmentId(appointmentId, ct))
                throw new InvalidOperationException("Ese turno ya tiene sesion ingresada");

            await _unitOfWork.BeginTransactionAsync(ct);

            try
            {
                var session = new Session
                {
                    AppointmentId = appointmentId,
                    Result = command.Result,
                    Observations = command.Observations,
                    GeneralEvolution = command.GeneralEvolution,
                    Discipline = SessionEnums.Disciplines.Kinesiology,
                };

                var sessionId = await _sessionRepository.InsertSessionAsync(session, ct);

                var metric = new KinesiologyMetric
                {
                    SessionId = sessionId,
                    PainScale = command.PainScale,
                    RangeOfMotion = command.RangeOfMotion,
                    MuscleStrength = command.MuscleStrength,
                    Gait = command.Gait,
                    Edema = command.Edema,
                    FunctionalTest = command.FunctionalTest,
                    FunctionalTestResult = command.FunctionalTestResult,
                };

                var metricId = await _metricRepository.InsertKinesiologyMetricAsync(metric, ct);

                if (command.AttachedFiles != null && command.AttachedFiles.Count > 0)
                {
                    var attachedFiles = command.AttachedFiles.Select(file => new AttachedFile
                    {
                        SessionId = sessionId,
                        Bytes = file.Bytes,
                        ContentType = file.ContentType
                    }).ToList();

                    await _attachedFilesRepository.InsertFilesAsync(attachedFiles, ct);
                }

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
