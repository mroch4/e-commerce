using Payment.Domain.ValueObjects;

namespace Payment.Application.Common.Interfaces;

public interface IPaymentRepository
{
    Task<Payment.Domain.Entities.Payment?> GetByIdAsync(PaymentId id, CancellationToken cancellationToken);

    Task<Payment.Domain.Entities.Payment?> GetByIdempotencyKeyAsync(IdempotencyKey idempotencyKey, CancellationToken cancellationToken);

    void Add(Payment.Domain.Entities.Payment payment);
}
