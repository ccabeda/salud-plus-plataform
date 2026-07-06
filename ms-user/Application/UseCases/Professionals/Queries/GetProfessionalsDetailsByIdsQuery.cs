namespace Application.UseCases.Professionals.Queries;

public class GetProfessionalsDetailsByIdsQuery
{
    public List<int> ProfessionalIds { get; set; } = [];
    public int? RequesterClinicId { get; set; }
    public bool AllowCrossClinicAccess { get; set; }
}
