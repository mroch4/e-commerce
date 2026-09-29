namespace Payment.Application.Common.Interfaces;

/// <summary>
/// Abstraction over the (simulated) external payment processor. Infrastructure provides a fake
/// implementation with randomized latency/outcome so the application layer can be exercised
/// end-to-end without a real payment provider.
/// </summary>
public interface IPaymentGatewayClient
{
    Task<GatewayChargeResult> ChargeAsync(Guid paymentId, decimal amount, string currency, CancellationToken cancellationToken);
}

public sealed record GatewayChargeResult(bool Succeeded, string? GatewayReference, string? FailureReason);
