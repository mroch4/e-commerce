using System.Net;
using System.Net.Http.Json;
using FluentAssertions;

namespace Inventory.Tests.Integration;

public sealed class InventoryEndpointsTests : IClassFixture<InventoryApiFactory>
{
    private readonly HttpClient _client;

    public InventoryEndpointsTests(InventoryApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateInventoryItem_WithValidData_ReturnsCreated()
    {
        var productId = Guid.NewGuid();

        var response = await _client.PostAsJsonAsync("/inventory", new { productId, initialQuantity = 10 });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task GetInventoryItem_AfterCreate_ReturnsItem()
    {
        var productId = Guid.NewGuid();
        await _client.PostAsJsonAsync("/inventory", new { productId, initialQuantity = 10 });

        var response = await _client.GetFromJsonAsync<InventoryItemResponse>($"/inventory/{productId}");

        response!.ProductId.Should().Be(productId);
        response.QuantityOnHand.Should().Be(10);
    }

    [Fact]
    public async Task GetInventoryItem_WithUnknownProductId_ReturnsNotFound()
    {
        var response = await _client.GetAsync($"/inventory/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateInventoryItem_WithNegativeQuantity_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync("/inventory", new { productId = Guid.NewGuid(), initialQuantity = -1 });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task AdjustStock_AfterCreate_UpdatesQuantity()
    {
        var productId = Guid.NewGuid();
        await _client.PostAsJsonAsync("/inventory", new { productId, initialQuantity = 10 });

        var response = await _client.PostAsJsonAsync($"/inventory/{productId}/adjust", new { delta = 5 });

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var item = await _client.GetFromJsonAsync<InventoryItemResponse>($"/inventory/{productId}");
        item!.QuantityOnHand.Should().Be(15);
    }

    [Fact]
    public async Task ReserveStock_AfterCreate_IncreasesReservedQuantity()
    {
        var productId = Guid.NewGuid();
        await _client.PostAsJsonAsync("/inventory", new { productId, initialQuantity = 10 });

        var response = await _client.PostAsJsonAsync($"/inventory/{productId}/reserve", new { quantity = 4 });

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var item = await _client.GetFromJsonAsync<InventoryItemResponse>($"/inventory/{productId}");
        item!.QuantityReserved.Should().Be(4);
        item.QuantityAvailable.Should().Be(6);
    }

    [Fact]
    public async Task ReleaseReservation_AfterReserve_DecreasesReservedQuantity()
    {
        var productId = Guid.NewGuid();
        await _client.PostAsJsonAsync("/inventory", new { productId, initialQuantity = 10 });
        await _client.PostAsJsonAsync($"/inventory/{productId}/reserve", new { quantity = 4 });

        var response = await _client.PostAsJsonAsync($"/inventory/{productId}/release", new { quantity = 2 });

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var item = await _client.GetFromJsonAsync<InventoryItemResponse>($"/inventory/{productId}");
        item!.QuantityReserved.Should().Be(2);
    }

    private sealed record InventoryItemResponse(Guid ProductId, int QuantityOnHand, int QuantityReserved, int QuantityAvailable, int Version);
}
