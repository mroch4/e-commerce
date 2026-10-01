namespace eCommerce.Contracts.IntegrationEvents;

/// <summary>
/// Published by Payment once a charge for an order has been captured with the (simulated)
/// external gateway. Consumed by Order to mark the order as paid.
/// </summary>
public sealed record PaymentCapturedIntegrationEvent(
    Guid EventId,
    DateTimeOffset OccurredOnUtc,
    Guid PaymentId,
    Guid OrderId) : IIntegrationEvent;
