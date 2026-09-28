using Catalog.Application.Categories.Commands.CreateCategory;
using Catalog.Application.Categories.Queries.GetCategories;
using MediatR;
using Microsoft.AspNetCore.OutputCaching;

namespace Catalog.Api.Endpoints;

public static class CategoryEndpoints
{
    public static IEndpointRouteBuilder MapCategoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/categories").WithTags("Categories");

        group.MapGet("/", async (ISender sender, CancellationToken ct) =>
                Results.Ok(await sender.Send(new GetCategoriesQuery(), ct)))
            .CacheOutput(policy => policy.Expire(TimeSpan.FromMinutes(5)).Tag("categories"));

        group.MapPost("/", async (CreateCategoryCommand command, ISender sender, IOutputCacheStore cache, CancellationToken ct) =>
        {
            var id = await sender.Send(command, ct);
            await cache.EvictByTagAsync("categories", ct);
            return Results.Created($"/categories/{id}", new { id });
        });

        return app;
    }
}
