namespace eCommerce.Client.Services.Models;

public sealed record CartItemDto(Guid ProductId, string ProductName, decimal UnitPrice, int Quantity);

public sealed record CartDto(
    Guid Id,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    DateTimeOffset ExpiresAt,
    IReadOnlyCollection<CartItemDto> Items);

public sealed record AddCartItemRequest(Guid ProductId, string ProductName, decimal UnitPrice, int Quantity);

public sealed record UpdateCartItemQuantityRequest(int Quantity);
