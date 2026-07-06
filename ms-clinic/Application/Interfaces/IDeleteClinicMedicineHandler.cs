namespace Application.Interfaces;

public interface IDeleteClinicMedicineHandler
{
    Task HandleAsync(int id, CancellationToken ct);
}
