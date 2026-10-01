namespace Search.Application.SearchDocuments;

public sealed record ProductSearchDocumentDto(
    Guid ProductId,
    string Name,
    string Description,
    string Category,
    decimal Price,
    bool InStock,
    DateTimeOffset UpdatedAt);
