using FluentValidation;

namespace Inventory.Application.InventoryItems.Commands.AdjustStock;

public sealed record AdjustStockCommand(Guid ProductId, int Delta);

public sealed class AdjustStockValidator : AbstractValidator<AdjustStockCommand>
{
    public AdjustStockValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.Delta).NotEqual(0);
    }
}
