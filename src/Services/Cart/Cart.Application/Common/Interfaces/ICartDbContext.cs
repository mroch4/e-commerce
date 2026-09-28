using Microsoft.EntityFrameworkCore;

namespace Cart.Application.Common.Interfaces;

public interface ICartDbContext
{
    DbSet<Domain.Entities.Cart> Carts { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
