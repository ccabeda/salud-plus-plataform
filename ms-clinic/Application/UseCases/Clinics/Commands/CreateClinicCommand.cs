namespace Application.UseCases.Clinics.Commands;

public class CreateClinicCommand
{
    public string Name { get; set; } = string.Empty;
    public string Venue { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; } = string.Empty;
    public List<int> AdminIds { get; set; } = [];
}
