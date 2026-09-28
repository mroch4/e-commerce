using FluentValidation;
using Inventory.Application.Common;
using Inventory.Application.Common.Handlers;
using Inventory.Application.Common.Interfaces;
using Inventory.Application.Common.Options;
using Microsoft.Extensions.Options;

namespace Inventory.Application.InventoryItems.Commands.ReserveStock;

public sealed class ReserveStockHandler(
    IInventoryRepository repository,
    IValidator<ReserveStockCommand> validator,
    IOptions<InventoryOptions> options)
    : ICommandHandler<ReserveStockCommand>
{
    public async Task HandleAsync(ReserveStockCommand command, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(command, cancellationToken);

        await ConcurrencyRetry.ExecuteAsync(options.Value.MaxConcurrencyRetries, async () =>
        {
            var item = await repository.GetByProductIdAsync(command.ProductId, cancellationToken)
                ?? throw new KeyNotFoundException($"Inventory item for product {command.ProductId} not found.");

            var expectedVersion = item.Version;
            item.Reserve(command.Quantity);

            await repository.UpdateAsync(item, expectedVersion, cancellationToken);
        });
    }
}
