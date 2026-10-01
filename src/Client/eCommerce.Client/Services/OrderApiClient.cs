using System.Net.Http.Json;
using eCommerce.Client.Services.Models;

namespace eCommerce.Client.Services;

public sealed class OrderApiClient(HttpClient httpClient)
{
    public async Task<Guid> PlaceOrderAsync(PlaceOrderCommand command, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync("/orders", command, cancellationToken);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<CreatedIdResponse>(cancellationToken);
        return result?.Id ?? Guid.Empty;
    }

    public async Task<OrderDto?> GetOrderAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.GetAsync($"/orders/{id:D}", cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<OrderDto>(cancellationToken);
    }

    public async Task ConfirmOrderAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsync($"/orders/{id:D}/confirm", content: null, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    private sealed record CreatedIdResponse(Guid Id);
}
