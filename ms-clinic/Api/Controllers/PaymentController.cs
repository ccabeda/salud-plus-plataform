
using Application.Interfaces;
using Application.UseCases.Payments.Commands;
using Application.UseCases.Payments.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MS_User.Controllers
{
    [ApiController]
    [Route("api/v1/payments")]
    public class PaymentController : ControllerBase
    {
        private readonly ICreatePaymentHandler _createPaymentHandler;
        private readonly IGetMonthlyIncomeHandler _getMonthlyIncomeHandler;

        public PaymentController(ICreatePaymentHandler createPaymentHandler, IGetMonthlyIncomeHandler getMonthlyIncomeHandler)
        {
            _createPaymentHandler = createPaymentHandler;
            _getMonthlyIncomeHandler = getMonthlyIncomeHandler;

        }

        [HttpPost]
        [Authorize(Roles = "Admin,Secretary")]
        public async Task<IActionResult> CreatePayment( [FromBody] CreatePaymentCommand command, CancellationToken ct)
        {
            await _createPaymentHandler.CreatePaymentAsync(command, ct);

            return Ok(new
            {
                message = "Payment created successfully"
            });
        }



        [HttpGet("monthly-income")]
        [Authorize(Roles = "Admin,Secretary,ClinicService")]
        public async Task<IActionResult> GetMonthlyIncome(
            [FromQuery] int adminId,
            [FromQuery] int month,
            [FromQuery] int year,
            CancellationToken ct)
        {
            var query = new GetMonthlyIncomeQuery
            {
                AdminId = adminId,
                Month = month,
                Year = year
            };

            var result = await _getMonthlyIncomeHandler.HandleAsync(query, ct);

            return Ok(result);
        }




    }
}