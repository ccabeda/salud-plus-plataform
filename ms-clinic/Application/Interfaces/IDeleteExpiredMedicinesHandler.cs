namespace Application.Interfaces;

public interface IDeleteExpiredMedicinesHandler
{
    Task HandleAsync(int clinicId, CancellationToken ct);
}
