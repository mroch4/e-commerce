namespace eCommerce.Client.Services.Models;

public sealed record CategoryDto(Guid Id, string Name);

public sealed record ProductDto(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    string Sku,
    Guid CategoryId,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
