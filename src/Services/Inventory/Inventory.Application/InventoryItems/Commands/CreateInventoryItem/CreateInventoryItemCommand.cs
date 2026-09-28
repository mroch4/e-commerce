using FluentValidation;

namespace Inventory.Application.InventoryItems.Commands.CreateInventoryItem;

public sealed record CreateInventoryItemCommand(Guid ProductId, int InitialQuantity);

public sealed class CreateInventoryItemValidator : AbstractValidator<CreateInventoryItemCommand>
{
    public CreateInventoryItemValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.InitialQuantity).GreaterThanOrEqualTo(0);
    }
}
