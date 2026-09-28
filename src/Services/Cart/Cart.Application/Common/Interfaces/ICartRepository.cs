namespace Cart.Application.Common.Interfaces;

public interface ICartRepository
{
    Task<Domain.Entities.Cart?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    void Add(Domain.Entities.Cart cart);
}
