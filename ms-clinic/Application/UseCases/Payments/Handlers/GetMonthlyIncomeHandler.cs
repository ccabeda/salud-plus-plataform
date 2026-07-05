using Application.DTOs;
using Application.Interfaces;
using Application.UseCases.Payments.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Payments.Handlers
{
    public class GetMonthlyIncomeHandler : IGetMonthlyIncomeHandler
    {
        private readonly IClinicRepository _clinicRepository;
        private readonly IPaymentRepository _paymentRepository;

        public GetMonthlyIncomeHandler(
            IClinicRepository clinicRepository,
            IPaymentRepository paymentRepository)
        {
            _clinicRepository = clinicRepository;
            _paymentRepository = paymentRepository;
        }

        public async Task<MonthlyIncomeResponse> HandleAsync(
            GetMonthlyIncomeQuery query,
            CancellationToken ct)
        {
            var clinic = await _clinicRepository.GetByAdminIdAsync(query.AdminId, ct);

            if (clinic == null)
                throw new InvalidOperationException("No se encontró clínica para ese admin.");

            var payments = await _paymentRepository
                .GetByClinicAndDateAsync(clinic.Id, query.Month, query.Year, ct);

            return new MonthlyIncomeResponse
            {
                TotalIncome = payments.Sum(p => p.PaidAmount),
                DiscountPaymentsCount = payments.Count(p => p.Discount > 0)
                
            };
        }



    }
}
