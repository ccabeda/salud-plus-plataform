namespace Application.UseCases.Patients.Commands;

public class RegisterPatientCommand
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public int ClinicId { get; set; }
    public DateTime BirthDate { get; set; }
    public string HealthInsurance { get; set; } = string.Empty;
}
