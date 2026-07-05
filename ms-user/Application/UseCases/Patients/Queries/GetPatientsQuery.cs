namespace Application.UseCases.Patients.Queries;

public class GetPatientsQuery
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? HealthInsurance { get; set; }
    public int? Points { get; set; }
    public string? Level { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
