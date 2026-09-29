using Payment.Application.Common.Interfaces;

namespace Payment.Infrastructure.Gateway;

/// <summary>
/// Stand-in for a real external payment processor (e.g. Stripe/Adyen). Simulates network latency
/// and a configurable random success/failure outcome so the saga's happy and unhappy paths can
/// both be exercised without any external dependency.
/// </summary>
public sealed class FakePaymentGatewayClient : IPaymentGatewayClient
{
    private static readonly Random Random = new();

    public async Task<GatewayChargeResult> ChargeAsync(Guid paymentId, decimal amount, string currency, CancellationToken cancellationToken)
    {
        await Task.Delay(Random.Next(50, 250), cancellationToken);

        // Simulate an occasional decline from the processor (~10%).
        if (Random.Next(0, 100) < 10)
            return new GatewayChargeResult(false, null, "Simulated gateway decline.");

        var gatewayReference = $"sim_{paymentId:N}";
        return new GatewayChargeResult(true, gatewayReference, null);
    }
}
