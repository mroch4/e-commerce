using eCommerce.Client.Services.Models;

namespace eCommerce.Client.Services;

public sealed class CartApiClient(HttpClient httpClient)
{
    public async Task EnsureCartAsync(Guid cartId, CancellationToken cancellationToken = default)
    {
        await httpClient.PostAsJsonAsync($"/carts/{cartId:D}", new { CartId = cartId }, cancellationToken);
    }

    public async Task<CartDto?> GetCartAsync(Guid cartId, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.GetAsync($"/carts/{cartId:D}", cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<CartDto>(cancellationToken);
    }

    public async Task AddItemAsync(Guid cartId, AddCartItemRequest request, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync($"/carts/{cartId:D}/items", request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateItemQuantityAsync(Guid cartId, Guid productId, int quantity, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PutAsJsonAsync(
            $"/carts/{cartId:D}/items/{productId:D}", new UpdateCartItemQuantityRequest(quantity), cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task RemoveItemAsync(Guid cartId, Guid productId, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.DeleteAsync($"/carts/{cartId:D}/items/{productId:D}", cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task ClearCartAsync(Guid cartId, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.DeleteAsync($"/carts/{cartId:D}", cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
