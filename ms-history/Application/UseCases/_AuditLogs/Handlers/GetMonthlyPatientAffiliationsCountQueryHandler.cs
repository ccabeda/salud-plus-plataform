using Application.Interfaces.Handlers._AuditLogs;
using Application.Interfaces.Repositories;
using Application.UseCases._AuditLogs.Queries;
using System.Threading.Tasks;

namespace Application.UseCases._AuditLogs.Handlers
{
    public class GetMonthlyPatientAffiliationsCountQueryHandler : IGetMonthlyPatientAffiliationsCountQueryHandler
    {
        private readonly IAuditLogRepository _repository;

        public GetMonthlyPatientAffiliationsCountQueryHandler(IAuditLogRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> HandleAsync(GetMonthlyPatientAffiliationsCountQuery query)
        {
            return await _repository.GetMonthlyPatientAffiliationsCountAsync(query.ClinicId, query.Year, query.Month);
        }
    }
}