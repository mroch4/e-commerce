using Catalog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Persistence;

public static class CatalogDbSeeder
{
    public static async Task SeedAsync(CatalogDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Products.AnyAsync(cancellationToken))
            return;

        var electronics = Category.Create("Electronics");
        var homeAndKitchen = Category.Create("Home & Kitchen");
        var books = Category.Create("Books");

        db.Categories.AddRange(electronics, homeAndKitchen, books);

        var products = new[]
        {
            Product.Create("Wireless Headphones", "Over-ear Bluetooth headphones with noise cancellation.", 89.99m, "ELEC-001", electronics.Id),
            Product.Create("Smartphone Stand", "Adjustable aluminum stand for phones and tablets.", 15.49m, "ELEC-002", electronics.Id),
            Product.Create("4K Streaming Stick", "Compact streaming device with voice remote.", 39.99m, "ELEC-003", electronics.Id),
            Product.Create("Stainless Steel Cookware Set", "10-piece cookware set, dishwasher safe.", 149.99m, "HOME-001", homeAndKitchen.Id),
            Product.Create("Electric Kettle", "1.7L rapid-boil kettle with auto shut-off.", 29.99m, "HOME-002", homeAndKitchen.Id),
            Product.Create("Memory Foam Pillow", "Ergonomic pillow for neck and back support.", 24.99m, "HOME-003", homeAndKitchen.Id),
            Product.Create("The Pragmatic Programmer", "A classic book on software craftsmanship.", 34.99m, "BOOK-001", books.Id),
            Product.Create("Clean Code", "A handbook of agile software craftsmanship.", 32.99m, "BOOK-002", books.Id),
        };

        db.Products.AddRange(products);

        await db.SaveChangesAsync(cancellationToken);

        foreach (var product in products)
            product.ClearDomainEvents();
    }
}
