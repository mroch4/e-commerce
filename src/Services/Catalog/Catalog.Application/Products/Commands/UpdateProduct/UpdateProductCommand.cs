using Catalog.Application.Common.Interfaces;
using MediatR;

namespace Catalog.Application.Products.Commands.UpdateProduct;

public sealed record UpdateProductCommand(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    Guid CategoryId) : IRequest;

public sealed class UpdateProductHandler(IProductRepository repository, ICatalogDbContext db)
    : IRequestHandler<UpdateProductCommand>
{
    public async Task Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Product {request.Id} not found.");

        product.UpdateDetails(request.Name, request.Description, request.Price, request.CategoryId);

        await db.SaveChangesAsync(cancellationToken);
    }
}
