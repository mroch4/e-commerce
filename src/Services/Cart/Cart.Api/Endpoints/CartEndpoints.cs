using Cart.Application.Carts.Commands.AddCartItem;
using Cart.Application.Carts.Commands.ClearCart;
using Cart.Application.Carts.Commands.CreateCart;
using Cart.Application.Carts.Commands.RemoveCartItem;
using Cart.Application.Carts.Commands.UpdateCartItemQuantity;
using Cart.Application.Carts.Queries.GetCartById;
using MediatR;

namespace Cart.Api.Endpoints;

public static class CartEndpoints
{
    public static IEndpointRouteBuilder MapCartEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/carts").WithTags("Carts");

        group.MapPost("/{cartId:guid}", async (Guid cartId, ISender sender, CancellationToken ct) =>
        {
            var id = await sender.Send(new CreateCartCommand(cartId), ct);
            return Results.Created($"/carts/{id}", new { id });
        });

        // Manual structured logging example: ILogger<T> is resolved from DI like any other
        // service - just add it as a parameter. Because ServiceDefaults.AddSerilogWithTracing()
        // already enriches every log event with the current Activity's TraceId/SpanId (via
        // Enrich.WithSpan()), these log lines automatically correlate with the HTTP request log
        // line emitted by UseSerilogRequestLogging() and with any OpenTelemetry trace for this
        // request - no need to pass a correlation ID manually. Always use the
        // {PlaceholderName} message template form (never string interpolation) so values stay
        // structured/queryable instead of being baked into the message text.
        group.MapGet("/{cartId:guid}", async (Guid cartId, ISender sender, ILogger<Program> logger, CancellationToken ct) =>
        {
            logger.LogInformation("Looking up cart {CartId}", cartId);

            var cart = await sender.Send(new GetCartByIdQuery(cartId), ct);

            if (cart is null)
            {
                logger.LogWarning("Cart {CartId} was not found", cartId);
                return Results.NotFound();
            }

            return Results.Ok(cart);
        });

        group.MapPost("/{cartId:guid}/items", async (Guid cartId, AddCartItemRequest request, ISender sender, CancellationToken ct) =>
        {
            var command = new AddCartItemCommand(cartId, request.ProductId, request.ProductName, request.UnitPrice, request.Quantity);
            await sender.Send(command, ct);
            return Results.NoContent();
        });

        group.MapPut("/{cartId:guid}/items/{productId:guid}", async (Guid cartId, Guid productId, UpdateCartItemQuantityRequest request, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new UpdateCartItemQuantityCommand(cartId, productId, request.Quantity), ct);
            return Results.NoContent();
        });

        group.MapDelete("/{cartId:guid}/items/{productId:guid}", async (Guid cartId, Guid productId, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new RemoveCartItemCommand(cartId, productId), ct);
            return Results.NoContent();
        });

        group.MapDelete("/{cartId:guid}", async (Guid cartId, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new ClearCartCommand(cartId), ct);
            return Results.NoContent();
        });

        return app;
    }
}

public sealed record AddCartItemRequest(Guid ProductId, string ProductName, decimal UnitPrice, int Quantity);
public sealed record UpdateCartItemQuantityRequest(int Quantity);
