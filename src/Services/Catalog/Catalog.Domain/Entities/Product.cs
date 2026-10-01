using Catalog.Domain.Common;
using Catalog.Domain.Events;
using Catalog.Domain.Exceptions;

namespace Catalog.Domain.Entities;

public sealed class Product
{
    private readonly List<IDomainEvent> _domainEvents = [];

    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public string Sku { get; private set; } = null!;
    public Guid CategoryId { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents;

    private Product() { }

    public static Product Create(string name, string description, decimal price, string sku, Guid categoryId)
    {
        EnsureValid(name, price);

        if (string.IsNullOrWhiteSpace(sku))
            throw new DomainException("Product SKU is required.");

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = description?.Trim() ?? string.Empty,
            Price = price,
            Sku = sku.Trim(),
            CategoryId = categoryId,
            IsActive = true,
            CreatedAt = DateTimeOffset.UtcNow
        };

        product._domainEvents.Add(new ProductUpserted(product.Id));

        return product;
    }

    public void UpdateDetails(string name, string description, decimal price, Guid categoryId)
    {
        EnsureValid(name, price);

        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        Price = price;
        CategoryId = categoryId;
        UpdatedAt = DateTimeOffset.UtcNow;

        _domainEvents.Add(new ProductUpserted(Id));
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTimeOffset.UtcNow;

        _domainEvents.Add(new ProductRemoved(Id));
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTimeOffset.UtcNow;

        _domainEvents.Add(new ProductUpserted(Id));
    }

    public void ClearDomainEvents() => _domainEvents.Clear();

    private static void EnsureValid(string name, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Product name is required.");

        if (price < 0)
            throw new DomainException("Product price cannot be negative.");
    }
}
