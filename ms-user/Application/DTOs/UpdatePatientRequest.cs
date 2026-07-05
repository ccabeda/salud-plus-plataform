
using Application.UseCases.Patients.Commands;

namespace Application.DTOs
{
    public class UpdatePatientRequest
    {
        public DateTime BirthDate { get; set; } = DateTime.MinValue;
        public string HealthInsurance { get; set; } = string.Empty;
        public int Points { get; set; } 
        public UpdatePatientCommand.Level PatientLevel { get; set; }
    }
}
