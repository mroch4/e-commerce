# eCommerce

A learning-focused, distributed e-commerce platform built to practice microservices patterns (DDD, CQRS, Outbox,
sync + async inter-service communication, observability). See [docs/seed.md](docs/seed.md) for the full goal,
service breakdown, and tech stack, and [AGENTS.md](AGENTS.md) for working conventions.

## Running locally

Infrastructure dependencies (message broker, etc.) run via Docker Compose:

```powershell
docker compose up -d
```

RabbitMQ management UI: http://localhost:15672 (guest/guest)

Each service is otherwise run directly via `dotnet run` against its own SQLite database file, independently of
the others, per the "keep services independently runnable on localhost" convention in `AGENTS.md`.

## Solution layout

See [src/README.md](src/README.md) for the per-service Clean/Onion project layout convention.
