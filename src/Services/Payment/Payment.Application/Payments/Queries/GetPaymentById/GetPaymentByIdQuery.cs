using MediatR;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Common.Interfaces;

namespace Payment.Application.Payments.Queries.GetPaymentById;

public sealed record GetPaymentByIdQuery(Guid Id) : IRequest<PaymentDto?>;

public sealed class GetPaymentByIdHandler(IPaymentDbContext db) : IRequestHandler<GetPaymentByIdQuery, PaymentDto?>
{
    public Task<PaymentDto?> Handle(GetPaymentByIdQuery request, CancellationToken cancellationToken) =>
        db.Payments.AsNoTracking()
            .Where(p => p.Id.Value == request.Id)
            .Select(p => new PaymentDto(
                p.Id.Value,
                p.OrderId.Value,
                p.Amount.Amount,
                p.Amount.Currency,
                p.Status,
                p.GatewayReference,
                p.FailureReason,
                p.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
}
