using Application.UseCases.Sessions.Commands;
using Domain.Entities;
using Domain.Enums;

namespace Application.UseCases.Sessions.Services;

public interface ISessionCreationService
{
    Task ValidateAppointmentForSessionAsync(Guid appointmentId, DateTime today, CancellationToken ct);
    Task<Guid> CreateSessionAsync(Guid appointmentId, CreateSessionCommand command, SessionEnums.Disciplines discipline, CancellationToken ct);
    Task SaveAttachedFilesAsync(Guid sessionId, IEnumerable<AttachedFileCommand> attachedFiles, CancellationToken ct);
}
