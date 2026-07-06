using Application.UseCases.MedicalHistories.Commands;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers.MedicalHistories
{
    public interface IDeleteMedicalHistoryCommandHandler
    {
        Task HandleAsync(DeleteMedicalHistoryCommand command);
    }
}
