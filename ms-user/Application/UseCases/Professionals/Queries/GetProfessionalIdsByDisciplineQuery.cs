namespace Application.UseCases.Professionals.Queries;

public class GetProfessionalIdsByDisciplineQuery
{
    public int DisciplineId { get; set; }
    public int? ClinicId { get; set; }
}
