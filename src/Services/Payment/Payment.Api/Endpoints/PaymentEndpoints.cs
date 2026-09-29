using MediatR;
using Payment.Application.Payments.Commands.InitiatePayment;
using Payment.Application.Payments.Commands.RefundPayment;
using Payment.Application.Payments.Queries.GetPaymentById;

namespace Payment.Api.Endpoints;

public static class PaymentEndpoints
{
    public static IEndpointRouteBuilder MapPaymentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/payments").WithTags("Payments");

        group.MapPost("/", async (InitiatePaymentCommand command, ISender sender, CancellationToken ct) =>
        {
            var id = await sender.Send(command, ct);
            return Results.Created($"/payments/{id}", new { id });
        });

        group.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var payment = await sender.Send(new GetPaymentByIdQuery(id), ct);
            return payment is not null ? Results.Ok(payment) : Results.NotFound();
        });

        group.MapPost("/{id:guid}/refund", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new RefundPaymentCommand(id), ct);
            return Results.NoContent();
        });

        return app;
    }
}
