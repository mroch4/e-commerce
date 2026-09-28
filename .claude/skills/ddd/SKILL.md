---
name: ddd
description: Domain-Driven Design tactical patterns for this repo - aggregates, entities, value objects, domain events, repositories. Apply especially in Order and Inventory services.
invocable: false
---

# Domain-Driven Design (Tactical Patterns)

## When to Use This Skill

Use when modeling or modifying a service's `Domain` project: Order, Inventory, and any service with real business
invariants (not simple CRUD like Catalog reads).

## Core Principles

1. **Rich domain model** - behavior lives on entities/aggregates, not in services/handlers.
2. **Aggregate = consistency boundary** - one aggregate root per transaction; reference other aggregates by id only.
3. **Value Objects for concepts without identity** - e.g. `Money`, `Address`, `Sku`. Immutable, equality by value.
4. **Domain Events for side effects** - raised by the aggregate, dispatched after persistence commit (paired with Outbox).
5. **Repositories per aggregate root** - not per table; interface lives in `Domain`/`Application`, implementation in `Infrastructure`.

## Aggregate Shape

```csharp
public sealed class Order : AggregateRoot<OrderId>
{
	private readonly List<OrderLine> _lines = [];
	public IReadOnlyList<OrderLine> Lines => _lines.AsReadOnly();
	public OrderStatus Status { get; private set; }

	public static Order Place(CustomerId customerId, IEnumerable<OrderLine> lines)
	{
		if (!lines.Any())
			throw new DomainException("Order must have at least one line.");

		var order = new Order(OrderId.New(), customerId, lines);
		order.Raise(new OrderPlaced(order.Id));
		return order;
	}

	public void MarkPaid()
	{
		if (Status != OrderStatus.Pending)
			throw new DomainException($"Cannot mark paid from status {Status}.");

		Status = OrderStatus.Paid;
		Raise(new OrderPaid(Id));
	}
}
```

- Constructors/factory methods enforce invariants; no public setters.
- Methods represent business operations (`MarkPaid`), not generic `Update()`.
- `Raise(...)` appends to an internal domain-events list; infrastructure collects and publishes them (see
  `microsoft-extensions-configuration` and Outbox notes below) after the transaction commits.

## Value Objects

```csharp
public readonly record struct Money(decimal Amount, string Currency)
{
	public static Money operator +(Money a, Money b)
	{
		if (a.Currency != b.Currency) throw new InvalidOperationException("Currency mismatch.");
		return a with { Amount = a.Amount + b.Amount };
	}
}
```

Use `record`/`readonly record struct` for value objects: free structural equality, immutability by default.

## Domain Events + Outbox (summary)

- Domain layer defines `IDomainEvent` marker + concrete events (`OrderPlaced`, `StockReserved`, ...). No dependency on
  messaging library (Wolverine) in `Domain`.
- `Infrastructure`/`Application` collects raised events on `SaveChanges` and writes them to an `OutboxMessage` table in
  the *same transaction* as the aggregate change (see Outbox pattern - deferred to a dedicated `outbox-pattern` skill
  if/when introduced; until then, keep the publish-after-commit dispatcher colocated with the service's persistence
  interceptor).

## Repositories

```csharp
public interface IOrderRepository
{
	Task<Order?> GetAsync(OrderId id, CancellationToken ct);
	void Add(Order order);
}
```

- Defined against the aggregate root only (no `IRepository<T>` generic soup).
- No `IQueryable` leaking out - repositories are for aggregate load/save, not reporting queries. Use read models/Dapper
  for query-side (see `database-performance` skill and CQRS skill).

## Anti-Patterns to Avoid

- Anemic domain models (public setters, logic in handlers/services instead of the entity).
- Aggregates that span multiple tables/roots in one transaction - reference by id, use eventual consistency instead.
- Leaking EF Core types (`DbSet`, `IQueryable`) into `Domain`.
