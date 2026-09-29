using FluentValidation;

namespace Payment.Application.Payments.Commands.RefundPayment;

public sealed class RefundPaymentValidator : AbstractValidator<RefundPaymentCommand>
{
    public RefundPaymentValidator()
    {
        RuleFor(c => c.PaymentId).NotEmpty();
    }
}
