using Cart.Application.Common.Interfaces;
using Cart.Application.Common.Options;
using MediatR;
using Microsoft.Extensions.Options;

namespace Cart.Application.Carts.Commands.AddCartItem;

public sealed record AddCartItemCommand(
    Guid CartId,
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity) : IRequest;

public sealed class AddCartItemHandler(ICartRepository repository, ICartDbContext db, IOptions<CartOptions> options)
    : IRequestHandler<AddCartItemCommand>
{
    public async Task Handle(AddCartItemCommand request, CancellationToken cancellationToken)
    {
        var cart = await repository.GetByIdAsync(request.CartId, cancellationToken)
            ?? throw new KeyNotFoundException($"Cart {request.CartId} not found.");

        var ttl = TimeSpan.FromMinutes(options.Value.ExpirationMinutes);
        cart.AddItem(request.ProductId, request.ProductName, request.UnitPrice, request.Quantity, ttl);

        await db.SaveChangesAsync(cancellationToken);
    }
}
