using Inventory.Application.Common.Handlers;
using Inventory.Application.InventoryItems;
using Inventory.Application.InventoryItems.Commands.AdjustStock;
using Inventory.Application.InventoryItems.Commands.CreateInventoryItem;
using Inventory.Application.InventoryItems.Commands.ReleaseReservation;
using Inventory.Application.InventoryItems.Commands.ReserveStock;
using Inventory.Application.InventoryItems.Queries.GetInventoryByProductId;

namespace Inventory.Api.Endpoints;

public static class InventoryEndpoints
{
    public static IEndpointRouteBuilder MapInventoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/inventory").WithTags("Inventory");

        group.MapPost("/", async (
            CreateInventoryItemRequest request,
            ICommandHandler<CreateInventoryItemCommand> handler,
            CancellationToken ct) =>
        {
            await handler.HandleAsync(new CreateInventoryItemCommand(request.ProductId, request.InitialQuantity), ct);
            return Results.Created($"/inventory/{request.ProductId}", new { request.ProductId });
        });

        group.MapGet("/{productId:guid}", async (
            Guid productId,
            IQueryHandler<GetInventoryByProductIdQuery, InventoryItemDto?> handler,
            CancellationToken ct) =>
        {
            var item = await handler.HandleAsync(new GetInventoryByProductIdQuery(productId), ct);
            return item is not null ? Results.Ok(item) : Results.NotFound();
        });

        group.MapPost("/{productId:guid}/adjust", async (
            Guid productId,
            AdjustStockRequest request,
            ICommandHandler<AdjustStockCommand> handler,
            CancellationToken ct) =>
        {
            await handler.HandleAsync(new AdjustStockCommand(productId, request.Delta), ct);
            return Results.NoContent();
        });

        group.MapPost("/{productId:guid}/reserve", async (
            Guid productId,
            ReserveStockRequest request,
            ICommandHandler<ReserveStockCommand> handler,
            CancellationToken ct) =>
        {
            await handler.HandleAsync(new ReserveStockCommand(productId, request.Quantity), ct);
            return Results.NoContent();
        });

        group.MapPost("/{productId:guid}/release", async (
            Guid productId,
            ReleaseReservationRequest request,
            ICommandHandler<ReleaseReservationCommand> handler,
            CancellationToken ct) =>
        {
            await handler.HandleAsync(new ReleaseReservationCommand(productId, request.Quantity), ct);
            return Results.NoContent();
        });

        return app;
    }
}

public sealed record CreateInventoryItemRequest(Guid ProductId, int InitialQuantity);
public sealed record AdjustStockRequest(int Delta);
public sealed record ReserveStockRequest(int Quantity);
public sealed record ReleaseReservationRequest(int Quantity);
