using Order.Domain.Exceptions;
using Order.Domain.ValueObjects;

namespace Order.Domain.Entities;

/// <summary>
/// A line item within an <see cref="Order"/>. Not an aggregate root - only reachable/mutable
/// through the owning <see cref="Order"/> aggregate.
/// </summary>
public sealed class OrderLine
{
    public Guid Id { get; private set; }
    public ProductId ProductId { get; private set; }
    public string ProductName { get; private set; } = null!;
    public int Quantity { get; private set; }
    public Money UnitPrice { get; private set; }

    public Money LineTotal => UnitPrice * Quantity;

    private OrderLine() { }

    public static OrderLine Create(ProductId productId, string productName, int quantity, Money unitPrice)
    {
        if (string.IsNullOrWhiteSpace(productName))
            throw new DomainException("Product name is required.");

        if (quantity <= 0)
            throw new DomainException("Quantity must be positive.");

        if (unitPrice.Amount < 0)
            throw new DomainException("Unit price cannot be negative.");

        return new OrderLine
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            ProductName = productName,
            Quantity = quantity,
            UnitPrice = unitPrice
        };
    }
}
