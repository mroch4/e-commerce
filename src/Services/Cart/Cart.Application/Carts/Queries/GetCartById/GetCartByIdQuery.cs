using Cart.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cart.Application.Carts.Queries.GetCartById;

public sealed record GetCartByIdQuery(Guid CartId) : IRequest<CartDto?>;

public sealed class GetCartByIdHandler(ICartDbContext db) : IRequestHandler<GetCartByIdQuery, CartDto?>
{
    public async Task<CartDto?> Handle(GetCartByIdQuery request, CancellationToken cancellationToken)
    {
        var cart = await db.Carts
            .Where(c => c.Id == request.CartId)
            .FirstOrDefaultAsync(cancellationToken);

        return cart is null
            ? null
            : new CartDto(
                cart.Id,
                cart.CreatedAt,
                cart.UpdatedAt,
                cart.ExpiresAt,
                cart.Items
                    .Select(i => new CartItemDto(i.ProductId, i.ProductName, i.UnitPrice, i.Quantity))
                    .ToList());
    }
}
