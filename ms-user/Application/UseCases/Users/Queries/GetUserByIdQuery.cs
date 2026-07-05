namespace Application.UseCases.Users.Queries;

public class GetUserByIdQuery
{
    public int Id { get; set; }
    public int? RequesterClinicId { get; set; }
}
