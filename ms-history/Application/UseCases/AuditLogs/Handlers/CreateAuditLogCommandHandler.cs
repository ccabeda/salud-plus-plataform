using Application.Constants;
using Application.Interfaces.Handlers.AuditLogs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.UseCases.AuditLogs.Commands;
using Domain.Entities;

namespace Application.UseCases.AuditLogs.Handlers
{
    public class CreateAuditLogCommandHandler : ICreateAuditLogCommandHandler
    {
        private readonly IAuditLogRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateTimeProvider _dateTimeProvider;

        public CreateAuditLogCommandHandler(
            IAuditLogRepository repository,
            IUnitOfWork unitOfWork,
            IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<Guid> HandleAsync(CreateAuditLogCommand command)
        {
            if (!AuditActions.IsValid(command.Action))
            {
                throw new ArgumentException($"La acción '{command.Action}' no es válida para la auditoría.");
            }

            var auditLog = new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = command.UserId,
                Action = command.Action,
                EntityType = command.EntityType,
                EntityId = command.EntityId,
                Details = command.Details,
                CreatedAt = _dateTimeProvider.UtcNow
            };

            await _repository.AddAsync(auditLog);
            await _unitOfWork.SaveChangesAsync();
            return auditLog.Id;
        }
    }
}
