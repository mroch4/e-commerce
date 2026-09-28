using Order.Domain.Entities;

namespace Order.Application.Common.Interfaces;

public interface IOrderDbContext
{
    Microsoft.EntityFrameworkCore.DbSet<Order.Domain.Entities.Order> Orders { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
