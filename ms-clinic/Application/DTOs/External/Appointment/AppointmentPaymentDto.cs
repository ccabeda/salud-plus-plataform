namespace Application.DTOs;

public class AppointmentPaymentDto
{
    public Guid AppointmentId { get; set; }
    public int PatientId { get; set; }
    public int ProfessionalId { get; set; }
    public string PatientLevel { get; set; } = string.Empty;
    public bool Free { get; set; }
    public decimal Price { get; set; }
    public decimal Discount { get; set; }
    public decimal FinalAmount { get; set; }
}
