using Inventory.Application.Common.Handlers;
using Inventory.Application.Common.Interfaces;

namespace Inventory.Application.InventoryItems.Queries.GetInventoryByProductId;

public sealed class GetInventoryByProductIdHandler(IInventoryRepository repository)
    : IQueryHandler<GetInventoryByProductIdQuery, InventoryItemDto?>
{
    public async Task<InventoryItemDto?> HandleAsync(GetInventoryByProductIdQuery query, CancellationToken cancellationToken)
    {
        var item = await repository.GetByProductIdAsync(query.ProductId, cancellationToken);

        return item is null
            ? null
            : new InventoryItemDto(item.ProductId, item.QuantityOnHand, item.QuantityReserved, item.QuantityAvailable, item.Version);
    }
}
