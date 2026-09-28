using FluentValidation;

namespace Inventory.Application.InventoryItems.Commands.ReleaseReservation;

public sealed record ReleaseReservationCommand(Guid ProductId, int Quantity);

public sealed class ReleaseReservationValidator : AbstractValidator<ReleaseReservationCommand>
{
    public ReleaseReservationValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.Quantity).GreaterThan(0);
    }
}
