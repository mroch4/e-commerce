using FluentValidation;
using Inventory.Application.Common.Handlers;
using Inventory.Application.Common.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Domain.Exceptions;

namespace Inventory.Application.InventoryItems.Commands.CreateInventoryItem;

public sealed class CreateInventoryItemHandler(
    IInventoryRepository repository,
    IValidator<CreateInventoryItemCommand> validator)
    : ICommandHandler<CreateInventoryItemCommand>
{
    public async Task HandleAsync(CreateInventoryItemCommand command, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(command, cancellationToken);

        var existing = await repository.GetByProductIdAsync(command.ProductId, cancellationToken);
        if (existing is not null)
            throw new DomainException($"Inventory item for product {command.ProductId} already exists.");

        var item = InventoryItem.Create(command.ProductId, command.InitialQuantity);
        await repository.InsertAsync(item, cancellationToken);
    }
}
