# AGENTS.md

Guidance for AI coding agents working in this repository. See `docs/seed.md` for full project background.

## Project

A learning-focused, distributed e-commerce platform used to practice microservices patterns. Correctness of patterns and clarity of demonstration matter more than production-hardening. No user auth/authz is explicitly out of scope.

## Solution layout

- Git monorepo, one solution: `eCommerce.slnx`.
- Each bounded context is its own service/project (Client, Catalog, Cart, Payment, Order, Inventory, Shipping, Notification, Search), following Clean/Onion architecture (Domain / Application / Infrastructure / API layers per service).
- Services communicate via HTTP and gRPC (sync) and Wolverine over a message broker (async). Prefer async messaging plus Outbox pattern for cross-service state changes; use sync calls for query/read scenarios.

## Tech stack (use these, don't introduce alternatives without asking)

- .NET 10, C#, ASP.NET Core Minimal APIs (with CORS), Blazor Web App for the client.
- Persistence: EF Core by default; Dapper is intentionally used in one service for comparison, don't "fix" that inconsistency.
- CQRS via MediatR by default; one service intentionally uses plain handlers for comparison, don't unify these.
- Validation: FluentValidation. Messaging: Wolverine. Resilience: Polly. Logging: Serilog. Observability: OpenTelemetry. API docs: OpenAPI.
- DB: SQLite initially.
- Tests: xUnit, integration tests via WebApplicationFactory. Add/maintain architecture tests (e.g. NetArchTest) to enforce Clean/Onion boundaries.
- CI: GitHub Actions. Containers: Docker (planned, not required yet).

## Patterns to apply deliberately

- DDD tactical patterns (aggregates, value objects, domain events) especially in Order, Inventory.
- Outbox pattern for reliable event publishing from services that own state changes.
- Idempotency for payment and any command that may be retried/replayed.
- Optimistic concurrency for Inventory stock/reservation.
- Caching (e.g. OutputCache) in Catalog for read-heavy queries.
- Comprehensive structured logging (Serilog) to trace a request/order across service boundaries, include correlation/trace IDs.

## Working conventions

- Follow existing skills under `.claude/skills/` when touching relevant areas (EF Core patterns, nullable reference types, concurrency, configuration/options, serialization, database performance), read the relevant SKILL.md before making related changes. If no relevant SKILL.md (DDD, Onion), add one for the future purpose and so that I have all the context recorded.
- Prefer existing NuGet packages already used elsewhere in the repo over adding new ones.
- Keep services independently runnable on localhost; avoid coupling that breaks that.
- When scaffolding a new service, mirror the structure/conventions of the most similar existing service rather than inventing a new layout.
- This repo is early-stage/mostly scaffolding, many services don't exist yet. When asked to add a service, confirm scope (layers, persistence choice, sync vs async endpoints) if not already decided in `docs/seed.md`.
- After a powershell command is allowed, write it to the `settings.json` keeping the convention.
