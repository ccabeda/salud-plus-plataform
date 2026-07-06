namespace Domain.Entities;

public class Clinic
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Venue { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;

    public ICollection<ClinicAdmin> ClinicAdmins { get; set; } = [];
    public ICollection<ClinicMedicine> ClinicMedicines { get; set; } = [];
    public ICollection<Payment> Payments { get; set; } = [];
}
