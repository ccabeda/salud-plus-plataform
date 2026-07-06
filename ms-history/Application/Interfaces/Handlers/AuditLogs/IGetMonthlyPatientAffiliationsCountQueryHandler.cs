using Application.UseCases.AuditLogs.Queries;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers.AuditLogs
{
    public interface IGetMonthlyPatientAffiliationsCountQueryHandler
    {
        Task<int> HandleAsync(GetMonthlyPatientAffiliationsCountQuery query);
    }
}
