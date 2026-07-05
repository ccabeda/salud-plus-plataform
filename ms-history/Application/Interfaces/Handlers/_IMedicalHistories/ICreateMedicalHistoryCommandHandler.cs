using Application.UseCases._MedicalHistories.Commands;
using System.Threading.Tasks;

namespace Application.Interfaces.Handlers._IMedicalHistories
{
    public interface ICreateMedicalHistoryCommandHandler
    {
        Task<int> HandleAsync(CreateMedicalHistoryCommand command);
    }
}
