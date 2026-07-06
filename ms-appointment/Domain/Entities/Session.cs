using Domain.Enums;

namespace Domain.Entities
{
    public class Session
    {
        public Guid Id { get; set; }
        public Guid AppointmentId { get; set; }
        public SessionEnums.Result Result { get; set; }
        public string Observations { get; set; } = string.Empty;
        public SessionEnums.GeneralEvolution GeneralEvolution { get; set; } 
        public SessionEnums.Disciplines Discipline {  get; set; }
        public bool MotivationalMessage { get; set; } = false;
        public Appointment Appointment { get; set; } = null!;

        public ICollection<AttachedFile> AttachedFiles { get; set; } = new List<AttachedFile>();
    }
}

