using Search.Domain.Exceptions;

namespace Search.Domain.Entities;

/// <summary>
/// Denormalized, read-optimized projection of a product used for keyword search.
/// Populated/updated by consuming Catalog (and eventually Inventory) events; never
/// authored directly by end users.
/// </summary>
public sealed class ProductSearchDocument
{
    public Guid ProductId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string Category { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public bool InStock { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private ProductSearchDocument() { }

    public static ProductSearchDocument Create(
        Guid productId,
        string name,
        string description,
        string category,
        decimal price,
        bool inStock,
        DateTimeOffset updatedAt)
    {
        if (productId == Guid.Empty)
            throw new DomainException("Product id is required.");

        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Name is required.");

        if (price < 0)
            throw new DomainException("Price cannot be negative.");

        return new ProductSearchDocument
        {
            ProductId = productId,
            Name = name,
            Description = description ?? string.Empty,
            Category = category ?? string.Empty,
            Price = price,
            InStock = inStock,
            UpdatedAt = updatedAt
        };
    }

    /// <summary>
    /// Rehydrates an existing document from persistence (e.g. Dapper row mapping).
    /// </summary>
    public static ProductSearchDocument Load(
        Guid productId,
        string name,
        string description,
        string category,
        decimal price,
        bool inStock,
        DateTimeOffset updatedAt) =>
        new()
        {
            ProductId = productId,
            Name = name,
            Description = description,
            Category = category,
            Price = price,
            InStock = inStock,
            UpdatedAt = updatedAt
        };

    public void Update(string name, string description, string category, decimal price, bool inStock, DateTimeOffset updatedAt)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Name is required.");

        if (price < 0)
            throw new DomainException("Price cannot be negative.");

        Name = name;
        Description = description ?? string.Empty;
        Category = category ?? string.Empty;
        Price = price;
        InStock = inStock;
        UpdatedAt = updatedAt;
    }
}
