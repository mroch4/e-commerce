using FluentValidation;

namespace Inventory.Application.InventoryItems.Commands.ReserveStock;

public sealed record ReserveStockCommand(Guid ProductId, int Quantity);

public sealed class ReserveStockValidator : AbstractValidator<ReserveStockCommand>
{
    public ReserveStockValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.Quantity).GreaterThan(0);
    }
}
