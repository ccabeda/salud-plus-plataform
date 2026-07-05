namespace Application.UseCases.Users.Queries;

public class GetUsersQuery
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Role { get; set; }
    public int? SpecialityId { get; set; }
    public int? ClinicId { get; set; }
    public bool IncludeServiceAccounts { get; set; } = false;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
