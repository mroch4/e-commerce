using Cart.Application.Common.Interfaces;
using Cart.Application.Common.Options;
using MediatR;
using Microsoft.Extensions.Options;

namespace Cart.Application.Carts.Commands.UpdateCartItemQuantity;

public sealed record UpdateCartItemQuantityCommand(Guid CartId, Guid ProductId, int Quantity) : IRequest;

public sealed class UpdateCartItemQuantityHandler(ICartRepository repository, ICartDbContext db, IOptions<CartOptions> options)
    : IRequestHandler<UpdateCartItemQuantityCommand>
{
    public async Task Handle(UpdateCartItemQuantityCommand request, CancellationToken cancellationToken)
    {
        var cart = await repository.GetByIdAsync(request.CartId, cancellationToken)
            ?? throw new KeyNotFoundException($"Cart {request.CartId} not found.");

        var ttl = TimeSpan.FromMinutes(options.Value.ExpirationMinutes);
        cart.UpdateItemQuantity(request.ProductId, request.Quantity, ttl);

        await db.SaveChangesAsync(cancellationToken);
    }
}
