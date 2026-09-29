using MediatR;
using Payment.Application.Common.Interfaces;
using Payment.Domain.ValueObjects;

namespace Payment.Application.Payments.Commands.InitiatePayment;

/// <summary>
/// Initiates a payment for an order and drives it through the saga's happy/unhappy path in one
/// step: persist Pending (idempotent on <paramref name="IdempotencyKey"/>), call the external
/// gateway, then transition to Authorized+Captured on success or Failed on decline/error.
/// </summary>
public sealed record InitiatePaymentCommand(Guid OrderId, decimal Amount, string Currency, string IdempotencyKey)
    : IRequest<Guid>;

public sealed class InitiatePaymentHandler(
    IPaymentRepository repository,
    IPaymentDbContext db,
    IPaymentGatewayClient gateway)
    : IRequestHandler<InitiatePaymentCommand, Guid>
{
    public async Task<Guid> Handle(InitiatePaymentCommand request, CancellationToken cancellationToken)
    {
        var idempotencyKey = new IdempotencyKey(request.IdempotencyKey);

        var existing = await repository.GetByIdempotencyKeyAsync(idempotencyKey, cancellationToken);
        if (existing is not null)
            return existing.Id.Value;

        var payment = Domain.Entities.Payment.Initiate(
            new OrderId(request.OrderId),
            new Money(request.Amount, request.Currency),
            idempotencyKey);

        repository.Add(payment);
        await db.SaveChangesAsync(cancellationToken);

        var result = await gateway.ChargeAsync(payment.Id.Value, request.Amount, request.Currency, cancellationToken);

        if (result.Succeeded)
        {
            payment.Authorize(result.GatewayReference!);
            payment.Capture();
        }
        else
        {
            payment.Fail(result.FailureReason ?? "Gateway declined the charge.");
        }

        await db.SaveChangesAsync(cancellationToken);

        return payment.Id.Value;
    }
}
