

using Application.UseCases.Patients.Commands;

namespace Application.DTOs
{
    public class PatientUpdatedResponse
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime DateOfBirth { get; set; } = DateTime.MinValue;
        public string HealthInsurance { get; set; } = string.Empty;
        public int Points { get; set; }
        public UpdatePatientCommand.Level PatientLevel { get; set; }
    }
}
