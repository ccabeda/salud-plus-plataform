using Application.DTOs;
using Application.UseCases.Payments.Queries;

namespace Application.Interfaces;

public interface IGetMonthlyIncomeHandler
{
    Task<MonthlyIncomeResponse> HandleAsync(GetMonthlyIncomeQuery query, CancellationToken ct);
}
