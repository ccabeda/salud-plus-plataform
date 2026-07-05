using Application.Interfaces.Handlers._AuditLogs;
using Application.Interfaces.Repositories;
using Application.UseCases._AuditLogs.Queries;
using Domain.Entities;
using System.Threading.Tasks;

namespace Application.UseCases._AuditLogs.Handlers
{
    public class GetAuditLogByIdQueryHandler : IGetAuditLogByIdQueryHandler
    {
        private readonly IAuditLogRepository _repository;

        public GetAuditLogByIdQueryHandler(IAuditLogRepository repository)
        {
            _repository = repository;
        }

        public async Task<AuditLog?> HandleAsync(GetAuditLogByIdQuery query)
        {
            return await _repository.GetByIdAsync(query.Id);
        }
    }
}