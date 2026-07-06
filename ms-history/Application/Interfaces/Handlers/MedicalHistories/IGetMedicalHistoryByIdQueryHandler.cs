using Application.UseCases.MedicalHistories.Queries;
using Domain.Entities;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers.MedicalHistories
{
    public interface IGetMedicalHistoryByIdQueryHandler
    {
        Task<MedicalHistory> HandleAsync(GetMedicalHistoryByIdQuery query);
    }
}
