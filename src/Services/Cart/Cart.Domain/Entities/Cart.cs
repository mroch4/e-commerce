using Cart.Domain.Exceptions;

namespace Cart.Domain.Entities;

public sealed class Cart
{
    private readonly List<CartItem> _items = [];

    public Guid Id { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }
    public IReadOnlyCollection<CartItem> Items => _items.AsReadOnly();

    private Cart() { }

    public static Cart Create(Guid id, TimeSpan ttl)
    {
        if (id == Guid.Empty)
            throw new DomainException("Cart id is required.");

        var now = DateTimeOffset.UtcNow;

        return new Cart
        {
            Id = id,
            CreatedAt = now,
            UpdatedAt = now,
            ExpiresAt = now.Add(ttl)
        };
    }

    public bool IsExpired(DateTimeOffset now) => now >= ExpiresAt;

    public void AddItem(Guid productId, string productName, decimal unitPrice, int quantity, TimeSpan ttl)
    {
        var existing = _items.FirstOrDefault(i => i.ProductId == productId);

        if (existing is not null)
            existing.IncreaseQuantity(quantity);
        else
            _items.Add(CartItem.Create(Id, productId, productName, unitPrice, quantity));

        Touch(ttl);
    }

    public void UpdateItemQuantity(Guid productId, int quantity, TimeSpan ttl)
    {
        var item = _items.FirstOrDefault(i => i.ProductId == productId)
            ?? throw new DomainException($"Product {productId} is not in the cart.");

        item.SetQuantity(quantity);

        Touch(ttl);
    }

    public void RemoveItem(Guid productId, TimeSpan ttl)
    {
        var item = _items.FirstOrDefault(i => i.ProductId == productId)
            ?? throw new DomainException($"Product {productId} is not in the cart.");

        _items.Remove(item);

        Touch(ttl);
    }

    public void Clear(TimeSpan ttl)
    {
        _items.Clear();

        Touch(ttl);
    }

    private void Touch(TimeSpan ttl)
    {
        var now = DateTimeOffset.UtcNow;
        UpdatedAt = now;
        ExpiresAt = now.Add(ttl);
    }
}
