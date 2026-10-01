using eCommerce.Client.Services.Models;

namespace eCommerce.Client.Services;

/// <summary>
/// Scoped (per-circuit) state that tracks the current shopper's cart id and caches the cart contents.
/// Note: since there is no authentication yet, the cart id is generated per browser circuit and is not
/// persisted across reloads. Revisit once user accounts/authentication are introduced.
/// </summary>
public sealed class CartState(CartApiClient cartApiClient)
{
    private bool _cartEnsured;

    public Guid CartId { get; } = Guid.NewGuid();

    public CartDto? Cart { get; private set; }

    public int ItemCount => Cart?.Items.Sum(i => i.Quantity) ?? 0;

    public event Action? Changed;

    public async Task<CartDto?> RefreshAsync(CancellationToken cancellationToken = default)
    {
        await EnsureCartAsync(cancellationToken);
        Cart = await cartApiClient.GetCartAsync(CartId, cancellationToken);
        Changed?.Invoke();
        return Cart;
    }

    public async Task AddItemAsync(Guid productId, string productName, decimal unitPrice, int quantity, CancellationToken cancellationToken = default)
    {
        await EnsureCartAsync(cancellationToken);
        await cartApiClient.AddItemAsync(CartId, new AddCartItemRequest(productId, productName, unitPrice, quantity), cancellationToken);
        await RefreshAsync(cancellationToken);
    }

    public async Task UpdateQuantityAsync(Guid productId, int quantity, CancellationToken cancellationToken = default)
    {
        await cartApiClient.UpdateItemQuantityAsync(CartId, productId, quantity, cancellationToken);
        await RefreshAsync(cancellationToken);
    }

    public async Task RemoveItemAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        await cartApiClient.RemoveItemAsync(CartId, productId, cancellationToken);
        await RefreshAsync(cancellationToken);
    }

    public async Task ClearAsync(CancellationToken cancellationToken = default)
    {
        await cartApiClient.ClearCartAsync(CartId, cancellationToken);
        await RefreshAsync(cancellationToken);
    }

    private async Task EnsureCartAsync(CancellationToken cancellationToken)
    {
        if (_cartEnsured)
        {
            return;
        }

        await cartApiClient.EnsureCartAsync(CartId, cancellationToken);
        _cartEnsured = true;
    }
}
