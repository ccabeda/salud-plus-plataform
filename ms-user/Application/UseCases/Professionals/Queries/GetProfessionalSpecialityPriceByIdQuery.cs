namespace Application.UseCases.Professionals.Queries;

public class GetProfessionalSpecialityPriceByIdQuery
{
    public int Id { get; set; }
    public int? RequesterClinicId { get; set; }
    public bool AllowCrossClinicAccess { get; set; }
}
