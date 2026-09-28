using Catalog.Application.Common.Interfaces;
using Catalog.Domain.Entities;
using MediatR;

namespace Catalog.Application.Products.Commands.CreateProduct;

public sealed record CreateProductCommand(
    string Name,
    string Description,
    decimal Price,
    string Sku,
    Guid CategoryId) : IRequest<Guid>;

public sealed class CreateProductHandler(IProductRepository repository, ICatalogDbContext db)
    : IRequestHandler<CreateProductCommand, Guid>
{
    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = Product.Create(request.Name, request.Description, request.Price, request.Sku, request.CategoryId);

        repository.Add(product);
        await db.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}
