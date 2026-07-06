namespace Application.UseCases.Professionals.Queries;

public class GetProfessionalByIdQuery
{
    public int Id { get; set; }
    public int? RequesterClinicId { get; set; }
    public bool AllowCrossClinicAccess { get; set; }
}
