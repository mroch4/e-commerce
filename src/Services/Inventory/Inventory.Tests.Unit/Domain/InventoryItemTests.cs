using FluentAssertions;
using Inventory.Domain.Exceptions;
using Inventory.Domain.Entities;

namespace Inventory.Tests.Unit.Domain;

public class InventoryItemTests
{
    [Fact]
    public void Create_WithValidData_SetsExpectedProperties()
    {
        var productId = Guid.NewGuid();

        var item = InventoryItem.Create(productId, 10);

        item.ProductId.Should().Be(productId);
        item.QuantityOnHand.Should().Be(10);
        item.QuantityReserved.Should().Be(0);
        item.QuantityAvailable.Should().Be(10);
        item.Version.Should().Be(1);
    }

    [Fact]
    public void Create_WithEmptyProductId_Throws()
    {
        var act = () => InventoryItem.Create(Guid.Empty, 10);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Create_WithNegativeQuantity_Throws()
    {
        var act = () => InventoryItem.Create(Guid.NewGuid(), -1);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void AdjustStock_WithPositiveDelta_IncreasesQuantityAndVersion()
    {
        var item = InventoryItem.Create(Guid.NewGuid(), 10);

        item.AdjustStock(5);

        item.QuantityOnHand.Should().Be(15);
        item.Version.Should().Be(2);
    }

    [Fact]
    public void AdjustStock_BelowReservedQuantity_Throws()
    {
        var item = InventoryItem.Create(Guid.NewGuid(), 10);
        item.Reserve(8);

        var act = () => item.AdjustStock(-5);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Reserve_WithSufficientStock_IncreasesReservedQuantity()
    {
        var item = InventoryItem.Create(Guid.NewGuid(), 10);

        item.Reserve(4);

        item.QuantityReserved.Should().Be(4);
        item.QuantityAvailable.Should().Be(6);
    }

    [Fact]
    public void Reserve_WithInsufficientStock_Throws()
    {
        var item = InventoryItem.Create(Guid.NewGuid(), 10);

        var act = () => item.Reserve(11);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Reserve_WithNonPositiveQuantity_Throws()
    {
        var item = InventoryItem.Create(Guid.NewGuid(), 10);

        var act = () => item.Reserve(0);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void ReleaseReservation_WithReservedQuantity_DecreasesReservedQuantity()
    {
        var item = InventoryItem.Create(Guid.NewGuid(), 10);
        item.Reserve(5);

        item.ReleaseReservation(3);

        item.QuantityReserved.Should().Be(2);
    }

    [Fact]
    public void ReleaseReservation_MoreThanReserved_Throws()
    {
        var item = InventoryItem.Create(Guid.NewGuid(), 10);
        item.Reserve(2);

        var act = () => item.ReleaseReservation(3);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Load_RehydratesItemWithGivenState()
    {
        var productId = Guid.NewGuid();

        var item = InventoryItem.Load(productId, 20, 5, 3);

        item.ProductId.Should().Be(productId);
        item.QuantityOnHand.Should().Be(20);
        item.QuantityReserved.Should().Be(5);
        item.Version.Should().Be(3);
    }
}
