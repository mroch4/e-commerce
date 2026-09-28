using Catalog.Application.Common.Interfaces;
using MediatR;

namespace Catalog.Application.Products.Commands.DeleteProduct;

public sealed record DeleteProductCommand(Guid Id) : IRequest;

public sealed class DeleteProductHandler(IProductRepository repository, ICatalogDbContext db)
    : IRequestHandler<DeleteProductCommand>
{
    public async Task Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Product {request.Id} not found.");

        repository.Remove(product);

        await db.SaveChangesAsync(cancellationToken);
    }
}
