using Application.DTOs;
using Application.UseCases.Payments.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IGetMonthlyIncomeHandler
    {
        Task<MonthlyIncomeResponse> HandleAsync(
            GetMonthlyIncomeQuery query,
            CancellationToken ct);

    }
}
