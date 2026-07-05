namespace Application.DTOs
{
    public class PatientDetailedData
    {
        public int PatientId { get; set; }

        public int UserId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Level { get; set; } = string.Empty;

        public int Points { get; set; }
    }
}