using Payment.Domain.Common;
using Payment.Domain.Events;
using Payment.Domain.Exceptions;
using Payment.Domain.ValueObjects;

namespace Payment.Domain.Entities;

/// <summary>
/// Payment aggregate root - the consistency boundary for the saga-like lifecycle of charging an
/// order: Pending -> Authorized -> Captured, with Failed/Refunded as terminal/compensating states.
/// The <see cref="IdempotencyKey"/> lets the API layer safely retry <see cref="Initiate"/> without
/// creating duplicate charges against the (simulated) external gateway.
/// </summary>
public sealed class Payment : AggregateRoot<PaymentId>
{
    public OrderId OrderId { get; private set; }
    public Money Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public IdempotencyKey IdempotencyKey { get; private set; }
    public string? GatewayReference { get; private set; }
    public string? FailureReason { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }

    private Payment() { }

    public static Payment Initiate(OrderId orderId, Money amount, IdempotencyKey idempotencyKey)
    {
        if (amount.Amount <= 0)
            throw new DomainException("Payment amount must be positive.");

        var payment = new Payment
        {
            Id = PaymentId.New(),
            OrderId = orderId,
            Amount = amount,
            Status = PaymentStatus.Pending,
            IdempotencyKey = idempotencyKey,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        payment.Raise(new PaymentInitiated(payment.Id, payment.OrderId, payment.Amount));

        return payment;
    }

    public void Authorize(string gatewayReference)
    {
        if (Status != PaymentStatus.Pending)
            throw new DomainException($"Cannot authorize a payment from status {Status}.");

        Status = PaymentStatus.Authorized;
        GatewayReference = gatewayReference;
        Raise(new PaymentAuthorized(Id, gatewayReference));
    }

    public void Capture()
    {
        if (Status != PaymentStatus.Authorized)
            throw new DomainException($"Cannot capture a payment from status {Status}.");

        Status = PaymentStatus.Captured;
        Raise(new PaymentCaptured(Id));
    }

    public void Fail(string reason)
    {
        if (Status is PaymentStatus.Captured or PaymentStatus.Refunded)
            throw new DomainException($"Cannot fail a payment from status {Status}.");

        Status = PaymentStatus.Failed;
        FailureReason = reason;
        Raise(new PaymentFailed(Id, reason));
    }

    public void Refund()
    {
        if (Status != PaymentStatus.Captured)
            throw new DomainException($"Cannot refund a payment from status {Status}.");

        Status = PaymentStatus.Refunded;
        Raise(new PaymentRefunded(Id));
    }
}
