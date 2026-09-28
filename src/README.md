# Services

This directory hosts every bounded-context service in the eCommerce monorepo. Each service follows the same
Clean/Onion layout, mirrored across services for consistency (see `AGENTS.md`).

## Layout convention

```
src/
  Services/
	<ServiceName>/
	  <ServiceName>.Domain/          # Entities, value objects, aggregates, domain events (no external deps)
	  <ServiceName>.Application/     # Use cases: CQRS commands/queries, handlers, validators, DTOs
	  <ServiceName>.Infrastructure/  # EF Core/Dapper persistence, messaging, external service clients
	  <ServiceName>.Api/             # ASP.NET Core Minimal API host, DI composition, OpenAPI
	  <ServiceName>.Tests.Unit/      # xUnit unit tests (Domain/Application)
	  <ServiceName>.Tests.Integration/ # WebApplicationFactory-based integration tests
	  <ServiceName>.Tests.Architecture/ # NetArchTest rules enforcing layer boundaries
  Client/
	Client.Web/                     # Blazor Web App
  BuildingBlocks/
	<Shared libraries, e.g. Outbox, Wolverine conventions, common OpenTelemetry setup>
```

## Services planned (see `docs/seed.md`)

- Catalog, Cart, Payment, Order, Inventory, Shipping, Notification, Search

Dependency direction is strictly inward: `Api` -> `Application` -> `Domain`, with `Infrastructure` implementing
interfaces defined in `Application`/`Domain`. No project may reference `Infrastructure` except `Api` (composition root).
