namespace Payment.Application.Common.Interfaces;

public interface IPaymentDbContext
{
    Microsoft.EntityFrameworkCore.DbSet<Payment.Domain.Entities.Payment> Payments { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
