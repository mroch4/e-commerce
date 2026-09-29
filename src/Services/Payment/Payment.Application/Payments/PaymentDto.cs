using Payment.Domain.Entities;

namespace Payment.Application.Payments;

public sealed record PaymentDto(
    Guid Id,
    Guid OrderId,
    decimal Amount,
    string Currency,
    PaymentStatus Status,
    string? GatewayReference,
    string? FailureReason,
    DateTimeOffset CreatedAtUtc);
