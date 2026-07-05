namespace Application.DTOs;

public class CreateProfessionalAgendaRequest
{
    public string WeekDay { get; set; } = string.Empty;
    public TimeOnly StartHour { get; set; }
    public TimeOnly EndHour { get; set; }
}
