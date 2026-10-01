using Search.Domain.Entities;

namespace Search.Application.Common.Interfaces;

public interface ISearchRepository
{
    Task<ProductSearchDocument?> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken);

    Task UpsertAsync(ProductSearchDocument document, CancellationToken cancellationToken);

    Task DeleteAsync(Guid productId, CancellationToken cancellationToken);

    /// <summary>
    /// Keyword search across name/description/category using a simple LIKE-based match.
    /// Kept intentionally simple at scaffold level; swap for FTS5/an external search
    /// engine if relevance ranking becomes a requirement.
    /// </summary>
    Task<IReadOnlyList<ProductSearchDocument>> SearchAsync(string queryText, int page, int pageSize, CancellationToken cancellationToken);
}
