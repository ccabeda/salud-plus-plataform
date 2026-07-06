using Application.UseCases.MedicalHistories.Commands;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers.MedicalHistories
{
    public interface ICreateMedicalHistoryCommandHandler
    {
        Task<int> HandleAsync(CreateMedicalHistoryCommand command);
    }
}
