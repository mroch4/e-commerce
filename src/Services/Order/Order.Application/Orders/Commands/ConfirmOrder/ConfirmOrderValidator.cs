using FluentValidation;

namespace Order.Application.Orders.Commands.ConfirmOrder;

public sealed class ConfirmOrderValidator : AbstractValidator<ConfirmOrderCommand>
{
    public ConfirmOrderValidator() => RuleFor(c => c.OrderId).NotEmpty();
}
