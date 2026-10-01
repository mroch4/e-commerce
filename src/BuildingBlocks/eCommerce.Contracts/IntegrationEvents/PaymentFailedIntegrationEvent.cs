namespace eCommerce.Contracts.IntegrationEvents;

/// <summary>
/// Published by Payment when a charge for an order could not be captured (gateway decline or
/// domain rule violation). Consumed by Order to cancel the order.
/// </summary>
public sealed record PaymentFailedIntegrationEvent(
    Guid EventId,
    DateTimeOffset OccurredOnUtc,
    Guid PaymentId,
    Guid OrderId,
    string Reason) : IIntegrationEvent;
