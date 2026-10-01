using FluentValidation;
using Search.Application.Common.Handlers;
using Search.Application.Common.Interfaces;

namespace Search.Application.SearchDocuments.Queries.SearchProducts;

public sealed class SearchProductsHandler(
    ISearchRepository repository,
    IValidator<SearchProductsQuery> validator)
    : IQueryHandler<SearchProductsQuery, IReadOnlyList<ProductSearchDocumentDto>>
{
    public async Task<IReadOnlyList<ProductSearchDocumentDto>> HandleAsync(SearchProductsQuery query, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(query, cancellationToken);

        var results = await repository.SearchAsync(query.QueryText, query.Page, query.PageSize, cancellationToken);

        return results
            .Select(d => new ProductSearchDocumentDto(d.ProductId, d.Name, d.Description, d.Category, d.Price, d.InStock, d.UpdatedAt))
            .ToList();
    }
}
