namespace Inventory.Application.InventoryItems;

public sealed record InventoryItemDto(
    Guid ProductId,
    int QuantityOnHand,
    int QuantityReserved,
    int QuantityAvailable,
    int Version);
