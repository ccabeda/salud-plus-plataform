using Application.Interfaces.Handlers.AuditLogs;
using Application.Interfaces.Repositories;
using Application.UseCases.AuditLogs.Queries;
using Domain.Entities;
using System.Threading.Tasks;

namespace Application.UseCases.AuditLogs.Handlers
{
    public class GetAuditLogByIdQueryHandler : IGetAuditLogByIdQueryHandler
    {
        private readonly IAuditLogRepository _repository;

        public GetAuditLogByIdQueryHandler(IAuditLogRepository repository)
        {
            _repository = repository;
        }

        public async Task<AuditLog> HandleAsync(GetAuditLogByIdQuery query)
        {
            return await _repository.GetByIdAsync(query.Id)
                ?? throw new KeyNotFoundException($"No se encontró el log de auditoría con ID {query.Id}.");
        }
    }
}
