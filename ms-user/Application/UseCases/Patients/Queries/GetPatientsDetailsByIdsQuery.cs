namespace Application.UseCases.Patients.Queries;

public class GetPatientsDetailsByIdsQuery
{
    public List<int> PatientIds { get; set; } = [];
    public int? RequesterClinicId { get; set; }
    public bool AllowCrossClinicAccess { get; set; }
}
