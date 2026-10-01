using Search.Application.Common.Handlers;
using Search.Application.SearchDocuments;
using Search.Application.SearchDocuments.Commands.IndexProduct;
using Search.Application.SearchDocuments.Commands.RemoveFromIndex;
using Search.Application.SearchDocuments.Queries.SearchProducts;

namespace Search.Api.Endpoints;

public static class SearchEndpoints
{
    public static IEndpointRouteBuilder MapSearchEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/search").WithTags("Search");

        group.MapGet("/", async (
            string q,
            int page,
            int pageSize,
            IQueryHandler<SearchProductsQuery, IReadOnlyList<ProductSearchDocumentDto>> handler,
            CancellationToken ct) =>
        {
            var results = await handler.HandleAsync(
                new SearchProductsQuery(q, page <= 0 ? 1 : page, pageSize <= 0 ? 20 : pageSize), ct);
            return Results.Ok(results);
        });

        var indexGroup = app.MapGroup("/search/index").WithTags("Search Index");

        indexGroup.MapPut("/{productId:guid}", async (
            Guid productId,
            IndexProductRequest request,
            ICommandHandler<IndexProductCommand> handler,
            CancellationToken ct) =>
        {
            await handler.HandleAsync(
                new IndexProductCommand(productId, request.Name, request.Description, request.Category, request.Price, request.InStock), ct);
            return Results.NoContent();
        });

        indexGroup.MapDelete("/{productId:guid}", async (
            Guid productId,
            ICommandHandler<RemoveFromIndexCommand> handler,
            CancellationToken ct) =>
        {
            await handler.HandleAsync(new RemoveFromIndexCommand(productId), ct);
            return Results.NoContent();
        });

        return app;
    }
}

public sealed record IndexProductRequest(string Name, string Description, string Category, decimal Price, bool InStock);
