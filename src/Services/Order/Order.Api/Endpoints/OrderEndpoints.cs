using MediatR;
using Order.Application.Orders;
using Order.Application.Orders.Commands.CancelOrder;
using Order.Application.Orders.Commands.CompleteOrder;
using Order.Application.Orders.Commands.ConfirmOrder;
using Order.Application.Orders.Commands.MarkOrderPaid;
using Order.Application.Orders.Commands.PlaceOrder;
using Order.Application.Orders.Commands.ShipOrder;
using Order.Application.Orders.Queries.GetOrderById;

namespace Order.Api.Endpoints;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/orders").WithTags("Orders");

        group.MapPost("/", async (PlaceOrderCommand command, ISender sender, CancellationToken ct) =>
        {
            var id = await sender.Send(command, ct);
            return Results.Created($"/orders/{id}", new { id });
        });

        group.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var order = await sender.Send(new GetOrderByIdQuery(id), ct);
            return order is not null ? Results.Ok(order) : Results.NotFound();
        });

        group.MapPost("/{id:guid}/confirm", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new ConfirmOrderCommand(id), ct);
            return Results.NoContent();
        });

        group.MapPost("/{id:guid}/pay", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new MarkOrderPaidCommand(id), ct);
            return Results.NoContent();
        });

        group.MapPost("/{id:guid}/cancel", async (Guid id, CancelOrderRequest request, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new CancelOrderCommand(id, request.Reason), ct);
            return Results.NoContent();
        });

        group.MapPost("/{id:guid}/ship", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new ShipOrderCommand(id), ct);
            return Results.NoContent();
        });

        group.MapPost("/{id:guid}/complete", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new CompleteOrderCommand(id), ct);
            return Results.NoContent();
        });

        return app;
    }
}

public sealed record CancelOrderRequest(string Reason);
