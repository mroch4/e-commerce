using Cart.Application.Common.Interfaces;
using Cart.Application.Common.Options;
using MediatR;
using Microsoft.Extensions.Options;

namespace Cart.Application.Carts.Commands.CreateCart;

public sealed record CreateCartCommand(Guid CartId) : IRequest<Guid>;

public sealed class CreateCartHandler(ICartRepository repository, ICartDbContext db, IOptions<CartOptions> options)
    : IRequestHandler<CreateCartCommand, Guid>
{
    public async Task<Guid> Handle(CreateCartCommand request, CancellationToken cancellationToken)
    {
        var existing = await repository.GetByIdAsync(request.CartId, cancellationToken);
        if (existing is not null)
            return existing.Id;

        var ttl = TimeSpan.FromMinutes(options.Value.ExpirationMinutes);
        var cart = Domain.Entities.Cart.Create(request.CartId, ttl);

        repository.Add(cart);
        await db.SaveChangesAsync(cancellationToken);

        return cart.Id;
    }
}
