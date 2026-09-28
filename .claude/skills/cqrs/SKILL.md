---
name: cqrs
description: CQRS with MediatR (default) and plain handlers (one intentional service) - command/query shape, handler conventions, FluentValidation pipeline, and read-model separation.
invocable: false
---

# CQRS (Commands, Queries, Handlers)

## When to Use This Skill

Use in any service's `Application` layer when defining a use case, and in `Api` when wiring an endpoint to it.

## Default: MediatR

Most services use MediatR for command/query dispatch. **One service intentionally uses plain handlers instead**
(per `AGENTS.md`) for comparison - don't "fix" that inconsistency by converting it to MediatR.

### Commands (writes)

```csharp
public sealed record PlaceOrderCommand(CustomerId CustomerId, IReadOnlyList<OrderLineDto> Lines)
    : IRequest<OrderId>;

public sealed class PlaceOrderHandler(IOrderRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<PlaceOrderCommand, OrderId>
{
    public async Task<OrderId> Handle(PlaceOrderCommand request, CancellationToken ct)
    {
        var order = Order.Place(request.CustomerId, request.Lines.Select(l => l.ToDomain()));
        repository.Add(order);
        await unitOfWork.SaveChangesAsync(ct);
        return order.Id;
    }
}
```

### Queries (reads)

```csharp
public sealed record GetOrderByIdQuery(OrderId Id) : IRequest<OrderDetailsDto?>;

public sealed class GetOrderByIdHandler(IOrderReadDbContext db) : IRequestHandler<GetOrderByIdQuery, OrderDetailsDto?>
{
    public Task<OrderDetailsDto?> Handle(GetOrderByIdQuery request, CancellationToken ct) =>
        db.Orders.AsNoTracking()
            .Where(o => o.Id == request.Id)
            .Select(OrderDetailsDto.Projection)
            .FirstOrDefaultAsync(ct);
}
```

- Queries bypass the repository/aggregate and read directly via EF Core `AsNoTracking()` projections or Dapper - see
  `database-performance` skill. Never load a full aggregate just to read data.

## Validation Pipeline (FluentValidation + MediatR)

```csharp
public sealed class PlaceOrderValidator : AbstractValidator<PlaceOrderCommand>
{
    public PlaceOrderValidator() =>
        RuleFor(c => c.Lines).NotEmpty();
}
```

Register a `ValidationBehavior<TRequest, TResponse>` MediatR pipeline behavior so every command/query is validated
before the handler runs - don't call validators manually inside handlers.

## Plain Handler Alternative (comparison service)

When a service is designated to skip MediatR, use a direct interface + DI instead of `IRequest`/`IRequestHandler`:

```csharp
public interface IPlaceOrderUseCase
{
    Task<OrderId> ExecuteAsync(PlaceOrderCommand command, CancellationToken ct);
}

public sealed class PlaceOrderUseCase(IOrderRepository repository, IUnitOfWork unitOfWork) : IPlaceOrderUseCase
{
    public async Task<OrderId> ExecuteAsync(PlaceOrderCommand command, CancellationToken ct) { /* same body */ }
}
```

Endpoints resolve the use case interface directly from DI instead of `ISender`. Validation is called explicitly at
the top of `ExecuteAsync` (no pipeline behavior available without MediatR).

## Endpoint Wiring (Minimal API)

```csharp
app.MapPost("/orders", async (PlaceOrderCommand command, ISender sender, CancellationToken ct) =>
{
    var id = await sender.Send(command, ct);
    return Results.Created($"/orders/{id}", new { id });
});
```

Endpoints only translate HTTP <-> command/query; no business logic, no direct repository/DbContext access.

## Anti-Patterns to Avoid

- Commands that return full read-model DTOs (return only the id/ack; fetch via a query if the caller needs details).
- Queries that load and mutate aggregates "just to read a field".
- Business logic inside MediatR handlers instead of the domain model (handlers should orchestrate, not decide).
- Mixing the two dispatch styles (MediatR vs plain handlers) within the same service.
