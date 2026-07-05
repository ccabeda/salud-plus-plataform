using Application.Interfaces.Handlers._AuditLogs;
using Application.Interfaces.Repositories;
using Application.UseCases._AuditLogs.Commands;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.UseCases._AuditLogs.Handlers
{
    public class BulkCreateAuditLogsCommandHandler : IBulkCreateAuditLogsCommandHandler
    {
        private readonly IAuditLogRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public BulkCreateAuditLogsCommandHandler(IAuditLogRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Guid>> HandleAsync(BulkCreateAuditLogsCommand command)
        {
            var validActions = new HashSet<string>
            {
                "PayAppointment", "UserCreation", "UserDelete",
                "PatientAbsenceAlert", "PatientWorseningAlert", "ProfessionalScheduleBlocked"
            };

            var auditLogs = new List<AuditLog>();
            var ids = new List<Guid>();

            foreach (var logCommand in command.Logs)
            {
                if (!validActions.Contains(logCommand.Action))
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
                    CreatedAt = DateTime.UtcNow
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