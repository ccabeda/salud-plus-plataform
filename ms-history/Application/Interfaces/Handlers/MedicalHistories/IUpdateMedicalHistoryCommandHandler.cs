using Application.UseCases.MedicalHistories.Commands;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers.MedicalHistories
{
    public interface IUpdateMedicalHistoryCommandHandler
    {
        Task HandleAsync(UpdateMedicalHistoryCommand command);
    }
}
