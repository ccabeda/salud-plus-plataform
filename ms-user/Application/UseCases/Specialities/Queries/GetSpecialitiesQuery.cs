namespace Application.UseCases.Specialities.Queries;

public class GetSpecialitiesQuery
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public int? DisciplineId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
