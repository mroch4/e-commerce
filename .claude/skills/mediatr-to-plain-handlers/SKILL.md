---
name: mediatr-to-plain-handlers
description: Agentic migration skill to replace MediatR command/query dispatch with plain handler classes (direct interface + DI) in a service's Application/Api layers - use when asked to remove MediatR from a specific service.
invocable: true
---

# Migrate MediatR to Plain Handlers

## When to Use This Skill

Invoke when the user asks to remove/replace MediatR usage in a service (or the whole solution) with plain
handlers, per the pattern already established in this repo (see `cqrs` skill's "Plain Handler Alternative").
This is a mechanical, multi-file refactor - treat it as a migration, not a redesign of use cases.

## Goal

For each MediatR `IRequest`/`IRequestHandler` pair in scope, produce:
- A use-case interface (`I{Name}UseCase`) with a single `ExecuteAsync(command/query, CancellationToken)` method.
- A use-case class implementing it, containing the original handler body unchanged.
- DI registration of the interface instead of MediatR's handler scanning.
- Endpoints updated to resolve/call the use-case interface instead of `ISender`/`IMediator`.
- Explicit validator invocation inside `ExecuteAsync` if FluentValidation was driven by a MediatR pipeline behavior.

## Discovery Steps

1. Use `grep_search` for `IRequest<`, `IRequest`, `IRequestHandler<`, `ISender`, `IMediator`, `AddMediatR` within the
   target service's project(s) to enumerate every command/query/handler and every endpoint call site.
2. Use `find_symbol` (Find All References) on `ISender`/`IMediator` to confirm all injection points (endpoints,
   background jobs, other handlers calling `Send`).
3. Check for a shared `ValidationBehavior<TRequest, TResponse>` MediatR pipeline behavior - its logic must move
   into each use case's `ExecuteAsync` (call the validator, throw/return failure consistent with existing
   conventions) since there is no pipeline without MediatR.
4. Check `Program.cs`/DI extension methods for `services.AddMediatR(...)` registration to remove and replace.

## Conversion Pattern

Before (MediatR):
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

After (plain handler):
```csharp
public sealed record PlaceOrderCommand(CustomerId CustomerId, IReadOnlyList<OrderLineDto> Lines);

public interface IPlaceOrderUseCase
{
	Task<OrderId> ExecuteAsync(PlaceOrderCommand command, CancellationToken ct);
}

public sealed class PlaceOrderUseCase(
	IOrderRepository repository,
	IUnitOfWork unitOfWork,
	IValidator<PlaceOrderCommand> validator) : IPlaceOrderUseCase
{
	public async Task<OrderId> ExecuteAsync(PlaceOrderCommand command, CancellationToken ct)
	{
		await validator.ValidateAndThrowAsync(command, ct);

		var order = Order.Place(command.CustomerId, command.Lines.Select(l => l.ToDomain()));
		repository.Add(order);
		await unitOfWork.SaveChangesAsync(ct);
		return order.Id;
	}
}
```

Rules:
- Record name stays the same; drop `: IRequest<T>` / `: IRequest`.
- Handler class renames `{Name}Handler` -> `{Name}UseCase`; method renames `Handle` -> `ExecuteAsync` with the
  same parameter order `(command/query, CancellationToken ct)`.
- Preserve constructor-injected dependencies as-is (primary constructor syntax if the original used it).
- If a validator existed for the command, inject `IValidator<TCommand>` and call it first in `ExecuteAsync`.
- Queries follow the same pattern (`I{Name}UseCase.ExecuteAsync(query, ct)` returning the DTO); no validator
  needed unless one already existed.

## Endpoint Wiring

Before:
```csharp
app.MapPost("/orders", async (PlaceOrderCommand command, ISender sender, CancellationToken ct) =>
{
	var id = await sender.Send(command, ct);
	return Results.Created($"/orders/{id}", new { id });
});
```

After:
```csharp
app.MapPost("/orders", async (PlaceOrderCommand command, IPlaceOrderUseCase useCase, CancellationToken ct) =>
{
	var id = await useCase.ExecuteAsync(command, ct);
	return Results.Created($"/orders/{id}", new { id });
});
```

Apply the same substitution anywhere `sender.Send(...)`/`mediator.Send(...)` is called (background jobs, other
use cases composing multiple steps - inject the specific use-case interfaces needed instead of `ISender`).

## DI Registration

Replace `services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(...))` with explicit registrations of every
use-case interface, e.g.:
```csharp
services.AddScoped<IPlaceOrderUseCase, PlaceOrderUseCase>();
services.AddScoped<IGetOrderByIdUseCase, GetOrderByIdUseCase>();
```
If the project has many use cases, consider a `scrutor`-based assembly scan already used elsewhere in the repo
instead of listing every one manually - check existing DI extension files for the established convention first.

## Cleanup

- Remove the `MediatR` package reference from the service's `.csproj` (and `FluentValidation.DependencyInjectionExtensions`
  pipeline wiring if it was MediatR-specific) once no `IRequest`/`ISender`/`IMediator` usages remain.
- Remove any `ValidationBehavior` pipeline behavior class that is now dead code.
- Update the `cqrs` skill / `AGENTS.md` note about "one intentional plain-handler service" if this migration
  changes which service is the plain-handler exemplar - confirm with the user before editing shared docs.

## Validation Steps

1. `grep_search` the migrated project for residual `MediatR|IRequest|ISender|IMediator` references - must be empty.
2. `get_errors` / `run_build` on the affected project(s) to confirm compilation.
3. `get_tests` + `run_tests` for the affected project to confirm behavior is unchanged.

## Anti-Patterns to Avoid

- Changing business logic while migrating - this is a dispatch-mechanism swap only.
- Leaving a mix of `ISender.Send` and direct use-case calls within the same service after migration.
- Forgetting to move FluentValidation invocation out of the (now removed) pipeline behavior into each use case.
- Migrating every service in the solution at once without confirming scope with the user first.
