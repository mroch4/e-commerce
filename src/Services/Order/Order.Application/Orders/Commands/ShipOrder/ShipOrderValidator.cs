using FluentValidation;

namespace Order.Application.Orders.Commands.ShipOrder;

public sealed class ShipOrderValidator : AbstractValidator<ShipOrderCommand>
{
    public ShipOrderValidator() => RuleFor(c => c.OrderId).NotEmpty();
}
