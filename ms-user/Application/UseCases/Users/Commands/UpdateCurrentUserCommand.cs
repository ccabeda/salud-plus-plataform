namespace Application.UseCases.Users.Commands;

public class UpdateCurrentUserCommand
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
}
