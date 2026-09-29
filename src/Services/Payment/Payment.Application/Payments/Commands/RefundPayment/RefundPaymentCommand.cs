using MediatR;
using Payment.Application.Common.Interfaces;
using Payment.Domain.ValueObjects;

namespace Payment.Application.Payments.Commands.RefundPayment;

public sealed record RefundPaymentCommand(Guid PaymentId) : IRequest;

public sealed class RefundPaymentHandler(IPaymentRepository repository, IPaymentDbContext db)
    : IRequestHandler<RefundPaymentCommand>
{
    public async Task Handle(RefundPaymentCommand request, CancellationToken cancellationToken)
    {
        var payment = await repository.GetByIdAsync(new PaymentId(request.PaymentId), cancellationToken)
            ?? throw new KeyNotFoundException($"Payment {request.PaymentId} was not found.");

        payment.Refund();
        await db.SaveChangesAsync(cancellationToken);
    }
}
