using Microsoft.EntityFrameworkCore;
using Payment.Application.Common.Interfaces;
using Payment.Domain.ValueObjects;
using Payment.Infrastructure.Persistence;

namespace Payment.Infrastructure.Repositories;

public sealed class PaymentRepository(PaymentDbContext db) : IPaymentRepository
{
    public Task<Payment.Domain.Entities.Payment?> GetByIdAsync(PaymentId id, CancellationToken cancellationToken) =>
        db.Payments.AsTracking().FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public Task<Payment.Domain.Entities.Payment?> GetByIdempotencyKeyAsync(IdempotencyKey idempotencyKey, CancellationToken cancellationToken) =>
        db.Payments.AsTracking().FirstOrDefaultAsync(p => p.IdempotencyKey == idempotencyKey, cancellationToken);

    public void Add(Payment.Domain.Entities.Payment payment) => db.Payments.Add(payment);
}
