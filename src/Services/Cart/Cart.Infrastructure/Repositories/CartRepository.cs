using Cart.Application.Common.Interfaces;
using Cart.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Cart.Infrastructure.Repositories;

public sealed class CartRepository(CartDbContext db) : ICartRepository
{
    public Task<Domain.Entities.Cart?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        db.Carts.AsTracking().FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public void Add(Domain.Entities.Cart cart) => db.Carts.Add(cart);
}
