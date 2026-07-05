using Domain.Enums;

namespace Application.DTOs
{
    public class MedicineAutocompleteResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Concentration { get; set; }
        public MedicineUnit Unit { get; set; }
        public int MatchScore { get; set; }
    }
}
