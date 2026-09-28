---
name: onion-architecture
description: Clean/Onion architecture layering for services in this repo - Domain, Application, Infrastructure, API projects, dependency direction, and NetArchTest enforcement.
invocable: false
---

# Clean/Onion Architecture

## When to Use This Skill

Use when scaffolding a new service or deciding which project a piece of code belongs in. See
[src/README.md](../../../src/README.md) for the concrete folder layout this maps to.

## Layers (inside-out)

1. **Domain** - entities, aggregates, value objects, domain events, domain exceptions. Zero external dependencies
   (no EF Core, no ASP.NET, no MediatR). See the `ddd` skill.
2. **Application** - use cases: CQRS commands/queries + handlers (see `cqrs` skill), FluentValidation validators,
   DTOs, and the *interfaces* that Infrastructure implements (`IOrderRepository`, `IEmailSender`, ...). Depends only
   on Domain.
3. **Infrastructure** - implements Application/Domain interfaces: EF Core `DbContext`/repositories (or Dapper),
   Wolverine message handlers/publishing, external HTTP/gRPC clients, Outbox dispatcher. Depends on Application +
   Domain.
4. **Api** - composition root: Minimal API endpoints, DI registration, middleware, OpenAPI, Serilog/OpenTelemetry
   wiring. Depends on all inner layers but contains no business logic itself.

## Dependency Rule

```
Api ──depends on──▶ Application ──depends on──▶ Domain
 │                                                  ▲
 └──depends on──▶ Infrastructure ───implements──────┘
```

- Dependencies only point inward. `Domain` knows nothing about `Application`, `Infrastructure`, or `Api`.
- `Infrastructure` depends on `Application`/`Domain` (to implement their interfaces), never the reverse.
- Only `Api` may reference `Infrastructure` directly, to wire up DI at startup.

## Project Reference Matrix

| Project        | May reference                          |
| -------------- | --------------------------------------- |
| Domain         | (none)                                  |
| Application    | Domain                                  |
| Infrastructure | Application, Domain                     |
| Api            | Application, Domain, Infrastructure     |

## Enforcing with NetArchTest

Add a `<Service>.Tests.Architecture` project per service:

```csharp
[Fact]
public void Domain_Should_Not_Reference_Other_Layers()
{
    var result = Types.InAssembly(typeof(Order).Assembly)
        .ShouldNot()
        .HaveDependencyOnAny("*.Application", "*.Infrastructure", "*.Api", "Microsoft.EntityFrameworkCore")
        .GetResult();

    result.IsSuccessful.Should().BeTrue();
}

[Fact]
public void Application_Should_Not_Reference_Infrastructure_Or_Api()
{
    var result = Types.InAssembly(typeof(PlaceOrderCommand).Assembly)
        .ShouldNot()
        .HaveDependencyOnAny("*.Infrastructure", "*.Api")
        .GetResult();

    result.IsSuccessful.Should().BeTrue();
}
```

Run these tests in CI (`.github/workflows/ci.yml` already runs `dotnet test` across the whole solution, so no extra
wiring needed once the project exists).

## Common Mistakes

- Putting EF Core entity configurations or `DbContext` in `Application` "for convenience" - belongs in
  `Infrastructure`.
- Referencing `Infrastructure` from `Application` to "reuse a helper" - extract the interface instead.
- Fat `Api` project with business logic in endpoint handlers - endpoints should only map HTTP <-> MediatR
  command/query and return results.
