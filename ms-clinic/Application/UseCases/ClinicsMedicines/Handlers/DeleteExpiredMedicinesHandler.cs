using Application.Interfaces;

namespace Application.UseCases.ClinicsMedicines.Handlers;

public class DeleteExpiredMedicinesHandler : IDeleteExpiredMedicinesHandler
{
    private readonly IClinicMedicineRepository _repository;

    public DeleteExpiredMedicinesHandler(IClinicMedicineRepository repository)
    {
        _repository = repository;
    }

    public async Task HandleAsync(int clinicId, CancellationToken ct)
    {
        var deleted = await _repository.DeleteExpiredMedicinesAsync(clinicId, ct);

        if (!deleted)
        {
            throw new KeyNotFoundException("No se encontraron medicamentos vencidos para eliminar.");
        }
    }
}
