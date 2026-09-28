# Project Structure

High-level overview of the repository layout. See [seed.md](./seed.md) for the full project background and [AGENTS.md](../AGENTS.md) for AI agent working conventions.

## Repository

```
eCommerce/
├── eCommerce.slnx              # Solution file (single monorepo solution)
├── AGENTS.md                   # Guidance for AI coding agents
├── .claude/
│   └── skills/                 # Domain-specific skill guides (EF Core, NRT, concurrency, config, serialization, etc.)
├── docs/
│   ├── seed.md                 # Original project brief: goals, services table, tech stack
│   └── project-structure.md    # This file
└── eCommerce/                  # Current scaffold project (ASP.NET Core Web API template)
	├── eCommerce.csproj
	├── Program.cs
	├── Controllers/
	│   └── WeatherForecastController.cs
	├── WeatherForecast.cs
	├── appsettings.json
	├── appsettings.Development.json
	├── eCommerce.http
	└── Properties/
		└── launchSettings.json
```

## Current state

The repo is early-stage/mostly scaffolding. Only a single default ASP.NET Core Web API project (`eCommerce/eCommerce.csproj`) exists today, containing the default template's `WeatherForecastController`. None of the planned bounded-context services below have been created yet.

## Planned architecture (per service, once scaffolded)

Each bounded context is intended to become its own service/project following Clean/Onion architecture:

```
<ServiceName>/
├── <ServiceName>.Domain/           # Entities, aggregates, value objects, domain events
├── <ServiceName>.Application/      # CQRS handlers (MediatR), validators (FluentValidation), DTOs
├── <ServiceName>.Infrastructure/   # EF Core (or Dapper) persistence, messaging (Wolverine), external integrations
├── <ServiceName>.Api/              # ASP.NET Core Minimal APIs, gRPC endpoints, composition root
└── <ServiceName>.Tests/            # xUnit unit tests + WebApplicationFactory integration tests
```

## Planned services

| Service           | Responsibility                                       |
| ----------------- | ---------------------------------------------------- |
| Client            | Blazor Web App UI                                    |
| Catalog           | Products, categories, descriptions (DDD, caching)    |
| Cart              | Shopping carts (state management, expiration)        |
| Payment           | Payment authorization/refunds (saga, idempotency)    |
| Order             | Order lifecycle (aggregates, CQRS, events)           |
| Inventory         | Stock/reservation (concurrency, optimistic locking)  |
| Shipping/Delivery | Shipment lifecycle (async workflows, state machines) |
| Notification      | Email/SMS/push (async consumers, retries)            |
| Search            | Product search (read models, denormalization)        |

## Cross-cutting conventions

- Services communicate via HTTP/gRPC (sync, mainly for reads) and Wolverine over a message broker (async, for cross-service state changes), typically paired with the Outbox pattern.
- Persistence defaults to EF Core; one service intentionally uses Dapper for comparison.
- CQRS defaults to MediatR; one service intentionally uses plain handlers for comparison.
- SQLite is the initial database choice.
- Architecture tests (e.g. NetArchTest) should enforce Clean/Onion layer boundaries as services are added.
- New services should mirror the structure/conventions of the most similar existing service rather than inventing a new layout.
