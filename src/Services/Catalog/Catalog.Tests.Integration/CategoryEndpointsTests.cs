using System.Net;
using System.Net.Http.Json;
using Catalog.Application.Categories.Commands.CreateCategory;
using FluentAssertions;

namespace Catalog.Tests.Integration;

public class CategoryEndpointsTests : IClassFixture<CatalogApiFactory>, IAsyncLifetime
{
    private readonly CatalogApiFactory _factory;
    private readonly HttpClient _client;

    public CategoryEndpointsTests(CatalogApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    public Task InitializeAsync() => _factory.ResetDatabaseAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task CreateCategory_WithValidData_ReturnsCreated()
    {
        var response = await _client.PostAsJsonAsync("/categories", new CreateCategoryCommand("Electronics"));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task CreateCategory_WithInvalidData_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync("/categories", new CreateCategoryCommand(""));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetCategories_AfterCreate_ReturnsList()
    {
        await _client.PostAsJsonAsync("/categories", new CreateCategoryCommand("Books"));

        var response = await _client.GetAsync("/categories");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
