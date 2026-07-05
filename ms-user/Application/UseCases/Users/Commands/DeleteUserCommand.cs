namespace Application.UseCases.Users.Commands;

public class DeleteUserCommand
{
    public int Id { get; set; }
    public int? RequesterClinicId { get; set; }
}
