using Application.DTOs;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface ISearchMedicinesFuzzyHandler
    {
        Task<IEnumerable<MedicineAutocompleteResponseDto>> HandleAsync(string query, CancellationToken ct = default);
    }
}