using Cart.Application.Common.Interfaces;
using Cart.Application.Common.Options;
using MediatR;
using Microsoft.Extensions.Options;

namespace Cart.Application.Carts.Commands.ClearCart;

public sealed record ClearCartCommand(Guid CartId) : IRequest;

public sealed class ClearCartHandler(ICartRepository repository, ICartDbContext db, IOptions<CartOptions> options)
    : IRequestHandler<ClearCartCommand>
{
    public async Task Handle(ClearCartCommand request, CancellationToken cancellationToken)
    {
        var cart = await repository.GetByIdAsync(request.CartId, cancellationToken)
            ?? throw new KeyNotFoundException($"Cart {request.CartId} not found.");

        cart.Clear(TimeSpan.FromMinutes(options.Value.ExpirationMinutes));

        await db.SaveChangesAsync(cancellationToken);
    }
}
