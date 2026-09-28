using System.Net;
using System.Net.Http.Json;
using FluentAssertions;

namespace Cart.Tests.Integration;

public sealed class CartEndpointsTests : IClassFixture<CartApiFactory>, IAsyncLifetime
{
    private readonly CartApiFactory _factory;
    private readonly HttpClient _client;

    public CartEndpointsTests(CartApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    public Task InitializeAsync() => _factory.ResetDatabaseAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task CreateCart_WithNewId_ReturnsCreated()
    {
        var cartId = Guid.NewGuid();

        var response = await _client.PostAsync($"/carts/{cartId}", content: null);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task GetCart_AfterCreate_ReturnsCart()
    {
        var cartId = Guid.NewGuid();
        await _client.PostAsync($"/carts/{cartId}", content: null);

        var response = await _client.GetAsync($"/carts/{cartId}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetCart_WithUnknownId_ReturnsNotFound()
    {
        var response = await _client.GetAsync($"/carts/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task AddItem_AfterCreate_ItemAppearsInCart()
    {
        var cartId = Guid.NewGuid();
        await _client.PostAsync($"/carts/{cartId}", content: null);

        var productId = Guid.NewGuid();
        var addResponse = await _client.PostAsJsonAsync($"/carts/{cartId}/items", new
        {
            productId,
            productName = "Widget",
            unitPrice = 9.99m,
            quantity = 2
        });

        addResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var getResponse = await _client.GetFromJsonAsync<CartResponse>($"/carts/{cartId}");
        getResponse!.Items.Should().ContainSingle(i => i.ProductId == productId && i.Quantity == 2);
    }

    [Fact]
    public async Task AddItem_WithInvalidData_ReturnsBadRequest()
    {
        var cartId = Guid.NewGuid();
        await _client.PostAsync($"/carts/{cartId}", content: null);

        var response = await _client.PostAsJsonAsync($"/carts/{cartId}/items", new
        {
            productId = Guid.NewGuid(),
            productName = string.Empty,
            unitPrice = 9.99m,
            quantity = 2
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task RemoveItem_AfterAdd_RemovesItem()
    {
        var cartId = Guid.NewGuid();
        await _client.PostAsync($"/carts/{cartId}", content: null);
        var productId = Guid.NewGuid();
        await _client.PostAsJsonAsync($"/carts/{cartId}/items", new
        {
            productId,
            productName = "Widget",
            unitPrice = 9.99m,
            quantity = 1
        });

        var response = await _client.DeleteAsync($"/carts/{cartId}/items/{productId}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task ClearCart_AfterAdd_RemovesAllItems()
    {
        var cartId = Guid.NewGuid();
        await _client.PostAsync($"/carts/{cartId}", content: null);
        await _client.PostAsJsonAsync($"/carts/{cartId}/items", new
        {
            productId = Guid.NewGuid(),
            productName = "Widget",
            unitPrice = 9.99m,
            quantity = 1
        });

        var response = await _client.DeleteAsync($"/carts/{cartId}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var getResponse = await _client.GetFromJsonAsync<CartResponse>($"/carts/{cartId}");
        getResponse!.Items.Should().BeEmpty();
    }

    private sealed record CartResponse(Guid Id, IReadOnlyCollection<CartItemResponse> Items);
    private sealed record CartItemResponse(Guid ProductId, string ProductName, decimal UnitPrice, int Quantity);
}
