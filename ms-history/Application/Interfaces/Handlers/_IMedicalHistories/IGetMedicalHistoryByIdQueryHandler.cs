using Application.UseCases._MedicalHistories.Queries;
using Domain.Entities;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers._IMedicalHistories
{
    public interface IGetMedicalHistoryByIdQueryHandler
    {
        Task<MedicalHistory?> HandleAsync(GetMedicalHistoryByIdQuery query);
    }
}
