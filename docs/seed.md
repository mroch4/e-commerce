# eCommerce platform

## Goal

I want to gain proficiency in distributed systems/microservices which I only know theoretically. Help me build some simple yet complete ecommerce platform so that I can observe some good practices and patterns in real project.

## Services

| Service               | Responsibility                     | What you'd practice                                          |
| --------------------- | ---------------------------------- | ------------------------------------------------------------ |
| **Client**            | UI Interface                       | Blazor App (to be easily changed to React/Angular in future) |
| **Catalog**           | Products, categories, descriptions | DDD, queries, caching                                        |
| **Cart**              | Shopping carts                     | State management, expiration                                 |
| **Payment**           | Payment authorization/refunds      | Saga, idempotency, external-service simulation               |
| **Order**             | Order lifecycle                    | Aggregates, CQRS, events                                     |
| **Inventory**         | Stock/reservation                  | Concurrency, optimistic locking                              |
| **Shipping/Delivery** | Shipment lifecycle                 | Async workflows, state machines                              |
| **Notification**      | Email/SMS/push                     | Async consumers, retries                                     |
| **Search**            | Product search                     | Read models, denormalization                                 |

## Guidelines

- no user authentication/authorization as the main focus to discover the microservice/distributor system architecture
- provide both synchronous (HTTP and gRPC) and asynchronous communication (via message broker) between appropriate services
- mostly run on localhost with yet minimal effort to deploy it in future (Docker)
- add comprehensive level of loggers to easily trace user's request lifecycle

## Tech stack

| Area              | Technology                                                                   |
| ----------------- | ---------------------------------------------------------------------------- |
| Language          | C#                                                                           |
| Runtime           | .NET 10                                                                      |
| Frontend          | Blazor Web App                                                               |
| API               | ASP.NET Core Minimal APIs (including CORS)                                   |
| Persistence       | EF Core (use Dapper for most appropiate service for the comparison purposes) |
| DB                | SQLite initially                                                             |
| CQRS              | MediatR (use plain handler for one service for the comparison purposes)      |
| Validation        | FluentValidation                                                             |
| Messaging         | Wolverine                                                                    |
| Resilience        | Polly                                                                        |
| API docs          | OpenAPI                                                                      |
| Testing           | xUnit                                                                        |
| Integration tests | WebApplicationFactory                                                        |
| Containers        | Docker (later)                                                               |
| Observability     | OpenTelemetry                                                                |
| Logging           | Serilog                                                                      |
| Architecture      | Clean/Onion                                                                  |
| Repository        | Git monorepo                                                                 |
| CI                | GitHub Actions                                                               |

Be aware of:

- DDD
- Outbox Pattern
- idempotency
- architecture tests
- caching, for example using OutputCache (Catalog)
- other technologies/libraries worth knowking learning
