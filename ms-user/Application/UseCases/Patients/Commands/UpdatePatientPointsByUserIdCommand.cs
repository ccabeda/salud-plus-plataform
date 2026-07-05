namespace Application.UseCases.Patients.Commands;

public class UpdatePatientPointsByUserIdCommand
{
    public int UserId { get; set; }
    public int Points { get; set; }
}
