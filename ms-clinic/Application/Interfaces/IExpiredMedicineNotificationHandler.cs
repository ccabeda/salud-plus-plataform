namespace Application.Interfaces;

public interface IExpiredMedicineNotificationHandler
{
    Task NotifyExpiredMedicinesAsync(CancellationToken ct);
}
