using Inventory.Domain.Exceptions;

namespace Inventory.Domain.Entities;

public sealed class InventoryItem
{
    public Guid ProductId { get; private set; }
    public int QuantityOnHand { get; private set; }
    public int QuantityReserved { get; private set; }
    public int Version { get; private set; }

    public int QuantityAvailable => QuantityOnHand - QuantityReserved;

    private InventoryItem() { }

    public static InventoryItem Create(Guid productId, int initialQuantity)
    {
        if (productId == Guid.Empty)
            throw new DomainException("Product id is required.");

        if (initialQuantity < 0)
            throw new DomainException("Initial quantity cannot be negative.");

        return new InventoryItem
        {
            ProductId = productId,
            QuantityOnHand = initialQuantity,
            QuantityReserved = 0,
            Version = 1
        };
    }

    /// <summary>
    /// Rehydrates an existing item from persistence (e.g. Dapper row mapping).
    /// </summary>
    public static InventoryItem Load(Guid productId, int quantityOnHand, int quantityReserved, int version) =>
        new()
        {
            ProductId = productId,
            QuantityOnHand = quantityOnHand,
            QuantityReserved = quantityReserved,
            Version = version
        };

    public void AdjustStock(int delta)
    {
        var newQuantity = QuantityOnHand + delta;

        if (newQuantity < QuantityReserved)
            throw new DomainException("Cannot reduce stock below the reserved quantity.");

        QuantityOnHand = newQuantity;
        Version++;
    }

    public void Reserve(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("Quantity to reserve must be positive.");

        if (quantity > QuantityAvailable)
            throw new DomainException($"Insufficient available stock for product {ProductId}.");

        QuantityReserved += quantity;
        Version++;
    }

    public void ReleaseReservation(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("Quantity to release must be positive.");

        if (quantity > QuantityReserved)
            throw new DomainException("Cannot release more than is currently reserved.");

        QuantityReserved -= quantity;
        Version++;
    }
}
