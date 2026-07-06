using Domain.Enums;

namespace Application.UseCases.Patients.Commands;

public class UpdatePatientCommand
{
    public int Id { get; set; }
    public int? RequesterClinicId { get; set; }
    public bool AllowCrossClinicAccess { get; set; }
    public DateTime DateOfBirth { get; set; } = DateTime.MinValue;
    public string HealthInsurance { get; set; } = string.Empty;
    public int Points { get; set; }
    public PatientLevel PatientLevel { get; set; }
}
