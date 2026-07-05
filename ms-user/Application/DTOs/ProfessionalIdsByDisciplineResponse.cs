namespace Application.DTOs;

public class ProfessionalIdsByDisciplineResponse
{
    public List<ProfessionalByDisciplineResponse> Professionals { get; set; } = [];
}

public class ProfessionalByDisciplineResponse
{
    public int ProfessionalId { get; set; }
    public int UserId { get; set; }
}
