namespace Application.DTOs;

public class MedicineStockResponseDto
{
    public int MedicineId { get; set; }
    public string MedicineName { get; set; } = string.Empty;
    public string ClinicName { get; set; } = string.Empty;
    public int Stock { get; set; }
    public decimal Price { get; set; }
    public DateTime ExpirationDate { get; set; }
}
