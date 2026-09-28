using Cart.Domain.Exceptions;

namespace Cart.Domain.Entities;

public sealed class CartItem
{
    public Guid Id { get; private set; }
    public Guid CartId { get; private set; }
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; } = null!;
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }

    private CartItem() { }

    internal static CartItem Create(Guid cartId, Guid productId, string productName, decimal unitPrice, int quantity)
    {
        EnsureValid(productName, unitPrice, quantity);

        return new CartItem
        {
            Id = Guid.NewGuid(),
            CartId = cartId,
            ProductId = productId,
            ProductName = productName.Trim(),
            UnitPrice = unitPrice,
            Quantity = quantity
        };
    }

    internal void IncreaseQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("Quantity to add must be positive.");

        Quantity += quantity;
    }

    internal void SetQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("Quantity must be positive.");

        Quantity = quantity;
    }

    private static void EnsureValid(string productName, decimal unitPrice, int quantity)
    {
        if (string.IsNullOrWhiteSpace(productName))
            throw new DomainException("Product name is required.");

        if (unitPrice < 0)
            throw new DomainException("Unit price cannot be negative.");

        if (quantity <= 0)
            throw new DomainException("Quantity must be positive.");
    }
}
