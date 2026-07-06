using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Sessions.Commands;
using Domain.Entities;
using Domain.Enums;

namespace Application.UseCases.Sessions.Services;

public class SessionCreationService : ISessionCreationService
{
    private readonly IRepositorySessionCommand _sessionRepository;
    private readonly IRepositoryAppointmentQuery _appointmentRepository;
    private readonly IRepositoryAttachedFilesCommand _attachedFilesRepository;

    public SessionCreationService(
        IRepositorySessionCommand sessionRepository,
        IRepositoryAppointmentQuery appointmentRepository,
        IRepositoryAttachedFilesCommand attachedFilesRepository)
    {
        _sessionRepository = sessionRepository;
        _appointmentRepository = appointmentRepository;
        _attachedFilesRepository = attachedFilesRepository;
    }

    public async Task ValidateAppointmentForSessionAsync(Guid appointmentId, DateTime today, CancellationToken ct)
    {
        if (!await _appointmentRepository.ExistAppointmentById(appointmentId, ct))
            throw new KeyNotFoundException("No existe un turno con esa id");

        if (!await _appointmentRepository.AppointmentIsActiveById(appointmentId, today, ct))
            throw new InvalidOperationException("El turno no es de hoy");

        if (!await _appointmentRepository.AppointmentAsistanceById(appointmentId, ct))
            throw new InvalidOperationException("El paciente aun no asiste al turno, no puede ingresar datos");

        if (await _sessionRepository.ExistSessionWithAppointmentId(appointmentId, ct))
            throw new InvalidOperationException("Ese turno ya tiene sesion ingresada");
    }

    public async Task<Guid> CreateSessionAsync(Guid appointmentId, CreateSessionCommand command, SessionEnums.Disciplines discipline, CancellationToken ct)
    {
        var session = new Session
        {
            AppointmentId = appointmentId,
            Result = command.Result,
            Observations = command.Observations,
            GeneralEvolution = command.GeneralEvolution,
            Discipline = discipline
        };

        return await _sessionRepository.InsertSessionAsync(session, ct);
    }

    public async Task SaveAttachedFilesAsync(Guid sessionId, IEnumerable<AttachedFileCommand> attachedFiles, CancellationToken ct)
    {
        var files = attachedFiles
            .Select(file => new AttachedFile
            {
                SessionId = sessionId,
                Bytes = file.Bytes,
                ContentType = file.ContentType
            })
            .ToList();

        if (files.Count == 0)
            return;

        await _attachedFilesRepository.InsertFilesAsync(files, ct);
    }
}
