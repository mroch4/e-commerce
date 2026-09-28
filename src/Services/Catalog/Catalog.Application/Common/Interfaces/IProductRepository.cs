using Catalog.Domain.Entities;

namespace Catalog.Application.Common.Interfaces;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    void Add(Product product);
    void Remove(Product product);
}
