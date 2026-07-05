using Application.Interfaces.Handlers._AuditLogs;
using Application.Interfaces.Repositories;
using Application.UseCases._AuditLogs.Commands;
using Domain.Entities;
using System;
using System.Threading.Tasks;

namespace Application.UseCases._AuditLogs.Handlers
{
    public class CreateAuditLogCommandHandler : ICreateAuditLogCommandHandler
    {
        private readonly IAuditLogRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateAuditLogCommandHandler(IAuditLogRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> HandleAsync(CreateAuditLogCommand command)
        {
            var validActions = new System.Collections.Generic.HashSet<string>
            {
                "PayAppointment", 
                "UserCreation", 
                "UserDelete",
                "PatientAbsenceAlert", 
                "PatientWorseningAlert", 
                "ProfessionalScheduleBlocked",
                "COMPLETE_EXERCISE"
            };

            if (!validActions.Contains(command.Action))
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
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(auditLog);
            await _unitOfWork.SaveChangesAsync();
            return auditLog.Id;
        }
    }
}