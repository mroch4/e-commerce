using Cart.Domain.Exceptions;
using FluentAssertions;
using CartAggregate = Cart.Domain.Entities.Cart;

namespace Cart.Tests.Unit.Domain;

public class CartTests
{
    private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(30);

    [Fact]
    public void Create_WithValidId_SetsExpectedProperties()
    {
        var id = Guid.NewGuid();

        var cart = CartAggregate.Create(id, Ttl);

        cart.Id.Should().Be(id);
        cart.Items.Should().BeEmpty();
        cart.ExpiresAt.Should().BeAfter(cart.CreatedAt);
    }

    [Fact]
    public void Create_WithEmptyId_Throws()
    {
        var act = () => CartAggregate.Create(Guid.Empty, Ttl);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void AddItem_WithNewProduct_AddsItem()
    {
        var cart = CartAggregate.Create(Guid.NewGuid(), Ttl);
        var productId = Guid.NewGuid();

        cart.AddItem(productId, "Widget", 9.99m, 2, Ttl);

        cart.Items.Should().ContainSingle(i => i.ProductId == productId && i.Quantity == 2);
    }

    [Fact]
    public void AddItem_WithExistingProduct_IncreasesQuantity()
    {
        var cart = CartAggregate.Create(Guid.NewGuid(), Ttl);
        var productId = Guid.NewGuid();

        cart.AddItem(productId, "Widget", 9.99m, 2, Ttl);
        cart.AddItem(productId, "Widget", 9.99m, 3, Ttl);

        cart.Items.Should().ContainSingle(i => i.ProductId == productId && i.Quantity == 5);
    }

    [Fact]
    public void UpdateItemQuantity_WithUnknownProduct_Throws()
    {
        var cart = CartAggregate.Create(Guid.NewGuid(), Ttl);

        var act = () => cart.UpdateItemQuantity(Guid.NewGuid(), 1, Ttl);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void RemoveItem_WithExistingProduct_RemovesIt()
    {
        var cart = CartAggregate.Create(Guid.NewGuid(), Ttl);
        var productId = Guid.NewGuid();
        cart.AddItem(productId, "Widget", 9.99m, 2, Ttl);

        cart.RemoveItem(productId, Ttl);

        cart.Items.Should().BeEmpty();
    }

    [Fact]
    public void Clear_RemovesAllItems()
    {
        var cart = CartAggregate.Create(Guid.NewGuid(), Ttl);
        cart.AddItem(Guid.NewGuid(), "Widget", 9.99m, 2, Ttl);
        cart.AddItem(Guid.NewGuid(), "Gadget", 19.99m, 1, Ttl);

        cart.Clear(Ttl);

        cart.Items.Should().BeEmpty();
    }

    [Fact]
    public void IsExpired_AfterExpiresAt_ReturnsTrue()
    {
        var cart = CartAggregate.Create(Guid.NewGuid(), TimeSpan.FromMinutes(-1));

        cart.IsExpired(DateTimeOffset.UtcNow).Should().BeTrue();
    }
}
