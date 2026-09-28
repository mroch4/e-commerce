using Catalog.Application.Products.Commands.CreateProduct;
using Catalog.Application.Products.Commands.DeleteProduct;
using Catalog.Application.Products.Commands.UpdateProduct;
using Catalog.Application.Products.Queries.GetProductById;
using Catalog.Application.Products.Queries.GetProducts;
using MediatR;
using Microsoft.AspNetCore.OutputCaching;

namespace Catalog.Api.Endpoints;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/products").WithTags("Products");

        group.MapGet("/", async (ISender sender, Guid? categoryId, bool? isActive, int page, int pageSize, CancellationToken ct) =>
        {
            var query = new GetProductsQuery(
                categoryId,
                isActive,
                page == 0 ? 1 : page,
                pageSize == 0 ? 20 : pageSize);

            return Results.Ok(await sender.Send(query, ct));
        })
        .CacheOutput(policy => policy.Expire(TimeSpan.FromSeconds(30)).Tag("products"));

        group.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var product = await sender.Send(new GetProductByIdQuery(id), ct);
            return product is not null ? Results.Ok(product) : Results.NotFound();
        })
        .CacheOutput(policy => policy.Expire(TimeSpan.FromSeconds(30)).Tag("products"));

        group.MapPost("/", async (CreateProductCommand command, ISender sender, IOutputCacheStore cache, CancellationToken ct) =>
        {
            var id = await sender.Send(command, ct);
            await cache.EvictByTagAsync("products", ct);
            return Results.Created($"/products/{id}", new { id });
        });

        group.MapPut("/{id:guid}", async (Guid id, UpdateProductCommand command, ISender sender, IOutputCacheStore cache, CancellationToken ct) =>
        {
            if (id != command.Id)
                return Results.BadRequest("Route id does not match body id.");

            await sender.Send(command, ct);
            await cache.EvictByTagAsync("products", ct);
            return Results.NoContent();
        });

        group.MapDelete("/{id:guid}", async (Guid id, ISender sender, IOutputCacheStore cache, CancellationToken ct) =>
        {
            await sender.Send(new DeleteProductCommand(id), ct);
            await cache.EvictByTagAsync("products", ct);
            return Results.NoContent();
        });

        return app;
    }
}
