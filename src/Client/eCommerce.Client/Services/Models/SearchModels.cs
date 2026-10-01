namespace eCommerce.Client.Services.Models;

public sealed record ProductSearchDocumentDto(
    Guid ProductId,
    string Name,
    string Description,
    string Category,
    decimal Price,
    bool InStock,
    DateTimeOffset UpdatedAt);
