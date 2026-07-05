namespace Application.DTOs;

public class PatientPointsResponse
{
    public int UserId { get; set; }
    public int PatientId { get; set; }
    public int Points { get; set; }
    public string Level { get; set; } = string.Empty;
}
