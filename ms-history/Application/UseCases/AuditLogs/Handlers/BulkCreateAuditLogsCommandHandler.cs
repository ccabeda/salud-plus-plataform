using Application.Constants;
using Application.Interfaces.Handlers.AuditLogs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.UseCases.AuditLogs.Commands;
using Domain.Entities;

namespace Application.UseCases.AuditLogs.Handlers
{
    public class BulkCreateAuditLogsCommandHandler : IBulkCreateAuditLogsCommandHandler
    {
        private readonly IAuditLogRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateTimeProvider _dateTimeProvider;

        public BulkCreateAuditLogsCommandHandler(
            IAuditLogRepository repository,
            IUnitOfWork unitOfWork,
            IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<IEnumerable<Guid>> HandleAsync(BulkCreateAuditLogsCommand command)
        {
            var auditLogs = new List<AuditLog>();
            var ids = new List<Guid>();

            foreach (var logCommand in command.Logs)
            {
                if (!AuditActions.IsValid(logCommand.Action))
                {
                    throw new ArgumentException($"La acción '{logCommand.Action}' no es válida para la auditoría.");
                }

                var auditLog = new AuditLog
                {
                    Id = Guid.NewGuid(),
                    UserId = logCommand.UserId,
                    Action = logCommand.Action,
                    EntityType = logCommand.EntityType,
                    EntityId = logCommand.EntityId,
                    Details = logCommand.Details,
                    CreatedAt = _dateTimeProvider.UtcNow
                };

                auditLogs.Add(auditLog);
                ids.Add(auditLog.Id);
            }

            if (auditLogs.Any())
            {
                await _repository.AddRangeAsync(auditLogs);
                await _unitOfWork.SaveChangesAsync();
            }

            return ids;
        }
    }
}
