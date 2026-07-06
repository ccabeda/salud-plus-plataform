namespace Domain.Entities;

public class ClinicAdmin
{
    public int Id { get; set; }
    public int ClinicId { get; set; }
    public int AdminId { get; set; }

    public Clinic Clinic { get; set; } = null!;
}
