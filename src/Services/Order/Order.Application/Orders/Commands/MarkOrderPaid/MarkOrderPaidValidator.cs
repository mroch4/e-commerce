using FluentValidation;

namespace Order.Application.Orders.Commands.MarkOrderPaid;

public sealed class MarkOrderPaidValidator : AbstractValidator<MarkOrderPaidCommand>
{
    public MarkOrderPaidValidator() => RuleFor(c => c.OrderId).NotEmpty();
}
