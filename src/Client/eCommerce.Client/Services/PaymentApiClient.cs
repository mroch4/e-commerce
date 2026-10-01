using System.Net.Http.Json;

namespace eCommerce.Client.Services;

public sealed record InitiatePaymentCommand(Guid OrderId, decimal Amount, string Currency, string IdempotencyKey);

public sealed class PaymentApiClient(HttpClient httpClient)
{
    public async Task InitiatePaymentAsync(InitiatePaymentCommand command, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync("/payments", command, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
