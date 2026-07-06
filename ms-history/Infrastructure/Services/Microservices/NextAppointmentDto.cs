namespace Infrastructure.Services.Microservices;

public class NextAppointmentDto
{
    public int PatientId { get; set; }
    public int ProfessionalId { get; set; }
    public DateTime StartAt { get; set; }
}
