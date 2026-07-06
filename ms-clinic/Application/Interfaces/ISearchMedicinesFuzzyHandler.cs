using Application.DTOs;

namespace Application.Interfaces;

public interface ISearchMedicinesFuzzyHandler
{
    Task<IEnumerable<MedicineAutocompleteResponseDto>> HandleAsync(string query, CancellationToken ct = default);
}
