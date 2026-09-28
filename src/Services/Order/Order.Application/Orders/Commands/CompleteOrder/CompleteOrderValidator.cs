using FluentValidation;

namespace Order.Application.Orders.Commands.CompleteOrder;

public sealed class CompleteOrderValidator : AbstractValidator<CompleteOrderCommand>
{
    public CompleteOrderValidator() => RuleFor(c => c.OrderId).NotEmpty();
}
