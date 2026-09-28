using System.Net;
using System.Net.Http.Json;
using Catalog.Application.Categories.Commands.CreateCategory;
using Catalog.Application.Products.Commands.CreateProduct;
using Catalog.Application.Products;
using FluentAssertions;

namespace Catalog.Tests.Integration;

public class ProductEndpointsTests : IClassFixture<CatalogApiFactory>, IAsyncLifetime
{
    private readonly CatalogApiFactory _factory;
    private readonly HttpClient _client;

    public ProductEndpointsTests(CatalogApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    public Task InitializeAsync() => _factory.ResetDatabaseAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    private async Task<Guid> CreateCategoryAsync(string name = "Electronics")
    {
        var response = await _client.PostAsJsonAsync("/categories", new CreateCategoryCommand(name));
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<CreatedResponse>();
        return body!.Id;
    }

    [Fact]
    public async Task CreateProduct_WithValidData_ReturnsCreated()
    {
        var categoryId = await CreateCategoryAsync();
        var command = new CreateProductCommand("Widget", "desc", 9.99m, "SKU-CREATE-1", categoryId);

        var response = await _client.PostAsJsonAsync("/products", command);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task CreateProduct_WithInvalidData_ReturnsBadRequest()
    {
        var command = new CreateProductCommand("", "desc", 9.99m, "SKU-INVALID", Guid.NewGuid());

        var response = await _client.PostAsJsonAsync("/products", command);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetProductById_AfterCreate_ReturnsProduct()
    {
        var categoryId = await CreateCategoryAsync();
        var command = new CreateProductCommand("Widget", "desc", 9.99m, "SKU-GET-1", categoryId);
        var createResponse = await _client.PostAsJsonAsync("/products", command);
        var created = await createResponse.Content.ReadFromJsonAsync<CreatedResponse>();

        var response = await _client.GetAsync($"/products/{created!.Id}");
        var product = await response.Content.ReadFromJsonAsync<ProductDto>();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        product!.Name.Should().Be("Widget");
    }

    [Fact]
    public async Task GetProductById_WithUnknownId_ReturnsNotFound()
    {
        var response = await _client.GetAsync($"/products/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteProduct_AfterCreate_RemovesProduct()
    {
        var categoryId = await CreateCategoryAsync();
        var command = new CreateProductCommand("Widget", "desc", 9.99m, "SKU-DELETE-1", categoryId);
        var createResponse = await _client.PostAsJsonAsync("/products", command);
        var created = await createResponse.Content.ReadFromJsonAsync<CreatedResponse>();

        var deleteResponse = await _client.DeleteAsync($"/products/{created!.Id}");

        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    private sealed record CreatedResponse(Guid Id);
}
