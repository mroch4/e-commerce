---
name: automapper-to-plain-mapping
description: Agentic migration skill to replace AutoMapper (IMapper/CreateMap/Profile) usage with explicit mapping extension methods and plain object initialization - use when asked to remove AutoMapper from a specific service or the whole solution.
invocable: true
---

# Migrate AutoMapper to Plain Mapping

## When to Use This Skill

Invoke when the user asks to remove/replace AutoMapper (or Mapster/ExpressMapper) usage with explicit mapping
code. This aligns the codebase with the repo-wide ban on reflection-based mapping libraries documented in
`csharp-coding-standards/anti-patterns-and-reflection.md`. Treat this as a mechanical refactor: preserve mapping
semantics field-for-field, don't redesign DTOs or entities.

## Goal

For each AutoMapper `Profile`/`CreateMap<TSource, TDest>` pair in scope, produce:
- A `static class {Source/Group}Mappings` with `public static TDest ToXxx(this TSource source)` extension
  method(s) performing explicit, compile-time-checked property assignment (or object initializer).
- All call sites of `_mapper.Map<TDest>(source)` / `mapper.Map<TDest>(source, existingDest)` rewritten to call
  the new extension method.
- Removal of `Profile` classes, `AddAutoMapper(...)` DI registration, and the `AutoMapper`/`AutoMapper.Extensions.Microsoft.DependencyInjection`
  package references once no usages remain.

## Discovery Steps

1. Use `grep_search` (regex) for `IMapper|_mapper\.Map|mapper\.Map|CreateMap<|: Profile|AddAutoMapper` within the
   target project(s) to enumerate every profile, every `CreateMap<TSource, TDest>` pair, and every call site.
2. Use `find_symbol` (Find All References) on `IMapper` to confirm all injection points (handlers/use cases,
   controllers/endpoints, background jobs).
3. For each `CreateMap<TSource, TDest>()`, read the full profile to capture any `.ForMember(...)`,
   `.ForPath(...)`, `.Ignore()`, `.ConvertUsing(...)`, or flattening/unflattening conventions - these custom
   rules must be translated into explicit code, not dropped.
4. Note any reverse mappings (`.ReverseMap()`) - these need a second extension method in the opposite direction.
5. Check for `IMapper.Map(source, existingDestination)` (in-place update) call sites - these map to a method
   that mutates/returns an updated instance (e.g. `source.ApplyTo(existingDestination)` or a `with` expression
   for records), not a `ToXxx()` factory method.

## Conversion Pattern

Before (AutoMapper):
```csharp
public sealed class OrderProfile : Profile
{
	public OrderProfile()
	{
		CreateMap<Order, OrderSummaryDto>()
			.ForMember(d => d.CustomerName, o => o.MapFrom(s => s.Customer.FullName))
			.ForMember(d => d.ItemCount, o => o.MapFrom(s => s.Items.Count));

		CreateMap<CreateOrderRequest, Order>()
			.ForMember(d => d.Id, o => o.Ignore());
	}
}

// usage
var dto = _mapper.Map<OrderSummaryDto>(order);
var order = _mapper.Map<Order>(request);
```

After (explicit mapping extension methods):
```csharp
public static class OrderMappings
{
	public static OrderSummaryDto ToSummaryDto(this Order order) => new(
		OrderId: order.Id.Value.ToString(),
		CustomerName: order.Customer.FullName,
		ItemCount: order.Items.Count);

	public static Order ToOrder(this CreateOrderRequest request) => new(
		Id: OrderId.New(),
		CustomerId: request.CustomerId,
		Lines: request.Lines.Select(l => l.ToDomain()).ToList());
}

// usage
var dto = order.ToSummaryDto();
var order = request.ToOrder();
```

Rules:
- Method name convention: `To{DestinationTypeName}` (drop redundant suffixes like `Dto`/`Request` only when it
  keeps the name unambiguous; otherwise keep the full type name, e.g. `ToOrderSummaryDto`).
- One static class per logical mapping group (e.g. per aggregate or per source type), colocated near the DTOs
  or in a `Mappings`/`Extensions` folder matching existing project conventions - check the target project for
  an established pattern before creating a new one.
- `.ForMember(d => d.X, o => o.MapFrom(expr))` -> assign `X: expr` directly in the object initializer.
- `.ForMember(d => d.X, o => o.Ignore())` -> omit `X` from the initializer (defaults) or set explicitly if the
  constructor requires it.
- `.ReverseMap()` -> write a second explicit extension method in the reverse direction; do not assume symmetry,
  verify every field actually round-trips.
- In-place `Map(source, existingDestination)` -> prefer a `with` expression for immutable records
  (`existingDestination with { X = source.X }`) or an explicit `ApplyTo`/`UpdateFrom` method for mutable
  entities that mutates and returns the instance.
- Nested/flattened mappings (`s.Customer.FullName` -> `CustomerName`) become plain dotted member access in the
  initializer - no special handling needed since C# already supports this.
- Collections: `.ForMember(d => d.Items, o => o.MapFrom(s => s.Lines.Select(...)))` -> `Lines: source.Lines.Select(l => l.ToXxx()).ToList()`.

## Call Site Updates

Replace every `mapper.Map<TDest>(source)` with `source.ToXxx()`, and remove the `IMapper mapper` constructor
parameter from classes that no longer have any other use for it. Search again after editing to confirm no
`IMapper` injection remains unused.

## DI and Package Cleanup

- Remove `services.AddAutoMapper(...)` registration calls.
- Remove `AutoMapper` / `AutoMapper.Extensions.Microsoft.DependencyInjection` (or `Mapster`, `ExpressMapper`)
  package references from affected `.csproj` files once no usages remain anywhere in that project.
- Delete the now-empty `Profile` classes.

## Validation Steps

1. `grep_search` the migrated project for residual `IMapper|CreateMap<|: Profile|AutoMapper|Mapster` references
   - must be empty.
2. `get_errors` / `run_build` on the affected project(s) to confirm compilation (this also catches any property
   mismatches that AutoMapper would have silently produced at runtime).
3. `get_tests` + `run_tests` for the affected project to confirm mapped values are unchanged, especially for any
   previously custom `.ForMember`/`.ConvertUsing` rules.

## Anti-Patterns to Avoid

- Silently dropping a `.ForMember`/`.ConvertUsing` custom rule during conversion - every explicit rule in the
  profile must have an equivalent line in the new mapping method.
- Changing DTO/entity shapes while migrating - this is a mapping-mechanism swap only.
- Leaving a mix of `IMapper.Map` calls and explicit extension methods for the same mapping within one project.
- Introducing a generic/reflection-based helper (e.g. a home-grown mapper) instead of per-type explicit methods
  - that reintroduces the exact problem this migration removes.
