namespace Application.UseCases.Patients.Queries;

public class GetPatientByIdQuery
{
    public int Id { get; set; }
    public int? RequesterClinicId { get; set; }
    public bool AllowCrossClinicAccess { get; set; }
}
