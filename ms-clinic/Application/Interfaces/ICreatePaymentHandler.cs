using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.UseCases.Payments.Commands;

namespace Application.Interfaces
{
    public interface ICreatePaymentHandler
    {

        Task CreatePaymentAsync(
            CreatePaymentCommand command,
            CancellationToken ct);



    }
}
