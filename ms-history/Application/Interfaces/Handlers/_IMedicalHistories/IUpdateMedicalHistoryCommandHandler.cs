using Application.UseCases._MedicalHistories.Commands;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers._IMedicalHistories
{
    public interface IUpdateMedicalHistoryCommandHandler
    {
        Task HandleAsync(UpdateMedicalHistoryCommand command);
    }
}
