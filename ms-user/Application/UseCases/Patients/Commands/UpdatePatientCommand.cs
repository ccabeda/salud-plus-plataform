using System;

namespace Application.UseCases.Patients.Commands
{
    public class UpdatePatientCommand
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime DateOfBirth { get; set; } = DateTime.MinValue;
        public string HealthInsurance { get; set; } = string.Empty;
        public int Points { get; set; }
        public enum Level
        {
            Bronze,
            Silver,
            Gold,
            Platinum
        }
        public Level PatientLevel { get; set; }
    }
}
