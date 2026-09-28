using Cart.Application.Common.Interfaces;
using Cart.Application.Common.Options;
using MediatR;
using Microsoft.Extensions.Options;

namespace Cart.Application.Carts.Commands.RemoveCartItem;

public sealed record RemoveCartItemCommand(Guid CartId, Guid ProductId) : IRequest;

public sealed class RemoveCartItemHandler(ICartRepository repository, ICartDbContext db, IOptions<CartOptions> options)
    : IRequestHandler<RemoveCartItemCommand>
{
    public async Task Handle(RemoveCartItemCommand request, CancellationToken cancellationToken)
    {
        var cart = await repository.GetByIdAsync(request.CartId, cancellationToken)
            ?? throw new KeyNotFoundException($"Cart {request.CartId} not found.");

        cart.RemoveItem(request.ProductId, TimeSpan.FromMinutes(options.Value.ExpirationMinutes));

        await db.SaveChangesAsync(cancellationToken);
    }
}
