using Application.UseCases.Payments.Commands;

namespace Application.Interfaces;

public interface ICreatePaymentHandler
{
    Task HandleAsync(CreatePaymentCommand command, CancellationToken ct);
}
