using Application.Interfaces.Handlers.AuditLogs;
using Application.Interfaces.Repositories;
using Application.UseCases.AuditLogs.Queries;
using System.Threading.Tasks;

namespace Application.UseCases.AuditLogs.Handlers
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
            if (query.Year <= 0 || query.Month < 1 || query.Month > 12)
            {
                throw new ArgumentException("Año o mes inválido.");
            }

            return await _repository.GetMonthlyPatientAffiliationsCountAsync(query.ClinicId, query.Year, query.Month);
        }
    }
}
