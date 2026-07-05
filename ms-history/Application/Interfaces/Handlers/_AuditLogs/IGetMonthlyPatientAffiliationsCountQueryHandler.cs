using Application.UseCases._AuditLogs.Queries;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers._AuditLogs
{
    public interface IGetMonthlyPatientAffiliationsCountQueryHandler
    {
        Task<int> HandleAsync(GetMonthlyPatientAffiliationsCountQuery query);
    }
}
