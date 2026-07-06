using Domain.Enums;

namespace Domain.Entities
{
    public class Agenda
    {
        public int Id { get; set; }
        public int ProfessionalId { get; set; }
        public TimeOnly StartHour { get; set; }
        public TimeOnly EndHour { get; set; }
        public WeekDays WeekDay { get; set; }
    }
}
