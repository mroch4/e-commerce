# Implementation Plan — eCommerce Platform High-Level Roadmap

> Mirrors the active tracked plan (see plan tool state). Kept here so progress/status is visible in the repo itself,
> not just in the IDE's plan pane. Update the "Steps & Status" table as steps complete.

## Understanding

Build out a learning-focused distributed e-commerce platform (per [seed.md](seed.md) and [../AGENTS.md](../AGENTS.md))
from the original bare scaffold (single default WebAPI project) into a monorepo of independently runnable
microservices, starting with solution-level scaffolding, then Catalog as the first fully-implemented service,
followed by the remaining services at a lighter/roadmap level.

## Assumptions

- Each service follows Clean/Onion layering: Domain / Application / Infrastructure / API projects, mirroring
  conventions established with Catalog.
- No auth/authz per guidelines. SQLite for persistence initially. Wolverine for messaging (RabbitMQ broker),
  MediatR for CQRS (except one service using plain handlers, per `AGENTS.md` — to be decided).
- Docker Compose and CI are set up early but kept minimal.
- `.claude/skills` entries for DDD, Onion architecture, and CQRS are authored up front (done — step 4).

## Approach

Work top-down: repo-wide scaffolding first (solution structure, Docker/CI skeleton, skill docs), then fully build the
**Catalog** service end-to-end as the reference implementation, then scaffold remaining services (Cart, Inventory,
Order, Payment, Shipping, Notification, Search, Client) at roadmap granularity, deferring deep design decisions to a
scoping conversation when each step is reached.

## Steps & Status

| #   | Step                                                                                                                                                                           | Status       |
| --- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ------------ |
| 1   | Scaffold solution-level structure (folder layout, `Directory.Build.props`, slnx cleanup)                                                                                       | ✅ Completed |
| 2   | Docker Compose skeleton (RabbitMQ broker, service placeholders)                                                                                                                | ✅ Completed |
| 3   | CI skeleton (GitHub Actions build/test workflow)                                                                                                                               | ✅ Completed |
| 4   | Author missing skill docs (`ddd`, `onion-architecture`, `cqrs`)                                                                                                                | ✅ Completed |
| 5   | Scaffold and implement Catalog service (Domain/Application/Infrastructure/API, EF Core + SQLite, MediatR CQRS, FluentValidation, OutputCache, Serilog, OpenTelemetry, OpenAPI) | ✅ Completed |
| 6   | Add Catalog tests (xUnit unit, integration via WebApplicationFactory, architecture tests)                                                                                      | ✅ Completed |
| 7   | Scaffold Cart service                                                                                                                                                          | ✅ Completed |
| 8   | Scaffold Inventory service (optimistic concurrency; Dapper candidate)                                                                                                          | ✅ Completed |
| 9   | Scaffold Order service (aggregates, CQRS, domain events, Outbox)                                                                                                               | ✅ Completed |
| 10  | Scaffold Payment service (saga, idempotency, external-service simulation)                                                                                                      | ✅ Completed |
| 11  | Wire cross-service async messaging (Wolverine + broker + Outbox consistently)                                                                                                  | ✅ Completed   |
| 12  | Scaffold Client (Blazor Web App)                                                                                                                                               | ✅ Completed |
| 13  | Add end-to-end observability (Serilog correlation/trace IDs, OpenTelemetry tracing)                                                                                            | ✅ Completed |
| 14  | Scaffold Shipping/Delivery service (async workflows, state machines)                                                                                                           | ⏸️ Deferred |
| 15  | Scaffold Notification service (async consumers, retries)                                                                                                                       | ⏸️ Deferred |
| 16  | Scaffold Search service (read models, denormalization; plain-handler CQRS candidate)                                                                                           | ✅ Completed |
| 17  | Add centralized service discovery via .NET Aspire (AppHost + ServiceDefaults for Catalog/Cart/Inventory/Order)                                                                 | ✅ Completed |

## Open Questions

- Message broker for Wolverine: RabbitMQ selected in Docker Compose skeleton (step 2); confirm this is final.
- ~~Which service uses Dapper vs EF Core, and which uses plain handlers vs MediatR~~ — resolved by step 16: Search
  uses Dapper (read-model repository) and plain-handler CQRS (no MediatR); all other services use EF Core + MediatR.
- Fate of a future default/sample project — none currently exists; the original template project was removed in
  step 1.
- Aspire AppHost currently runs with `AspireUseCliBundle=false` since the Aspire CLI bundle could not be
  auto-provisioned in this environment (offline/network-restricted). Revisit once the CLI can be installed
  (`https://get.aspire.dev`) to regain full dashboard/DCP features.
- Reordered after step 10: async messaging (11), Client (12), and observability (13) were moved ahead of
  Shipping/Notification/Search (now 14–16, deferred) to get an end-to-end demoable slice (Catalog/Cart/Inventory/
  Order/Payment + messaging + UI + tracing) sooner. Step 11's messaging wiring will initially only have Order's and
  Payment's Outbox to dispatch from — a fuller saga chain arrives once 14–16 are picked back up.
- Step 13: OpenTelemetry/Serilog setup is now centralized in `eCommerce.ServiceDefaults` (`AddSerilogWithTracing`,
  Wolverine `ActivitySource` registration) instead of being duplicated per service; Serilog logs are enriched with
  TraceId/SpanId via `Serilog.Enrichers.Span` so logs correlate with OpenTelemetry traces. Known limitation: the
  Outbox dispatcher (`OutboxDispatcherBackgroundService`) publishes on a decoupled background poll loop, so a
  dispatched message's trace isn't a child of the original HTTP request's trace unless the outbox row persists a
  `traceparent` captured at write-time — left as a follow-up since it needs a schema change in Order/Payment's Outbox
  tables. Viewing traces end-to-end currently relies on the Aspire Dashboard (no external Jaeger/Seq added).
- Step 16: Search service was scaffolded on disk ahead of plan tracking and had not yet been wired into
  `eCommerce.slnx` or committed; added the six Search projects (Domain/Application/Infrastructure/Api/Tests.Unit/
  Tests.Architecture) to the solution via `dotnet sln add`. Confirms the plain-handler CQRS candidate decision from
  the open questions below — Search uses plain `ICommandHandler`/handler classes instead of MediatR, with Dapper for
  the read-model repository (`SearchRepository`/`SearchDbConnectionFactory`).
- Step 16 (follow-up): Search was only in the solution file, not actually running or receiving data — it had no
  Aspire AppHost entry, no Client reference, and no messaging. Fixed: `eCommerce.AppHost` now starts `search-api`
  (with a RabbitMq reference) and the Client references it; Catalog gained an Outbox (`Catalog.Infrastructure.Outbox`,
  mirroring Order's `DomainEventsToOutboxInterceptor`/`EfOutboxStore`, plus a hand-authored `AddOutboxMessages`
  migration since the local `dotnet-ef` tool crashes with a Roslyn/VB-workspace version conflict in this
  environment) and now raises `ProductUpserted`/`ProductRemoved` domain events on create/update/activate/deactivate,
  published as `ProductUpsertedIntegrationEvent`/`ProductRemovedFromCatalogIntegrationEvent` via
  `eCommerce.Messaging`. Search.Api consumes both via new Wolverine handlers under `Search.Api/Messaging/`, calling
  its existing `IndexProductCommand`/`RemoveFromIndexCommand` handlers. Search is now fully wired end-to-end;
  `InStock` is temporarily sourced from `Product.IsActive` until Inventory is integrated with Search.
