using System.Net.Http.Json;
using eCommerce.Client.Services.Models;

namespace eCommerce.Client.Services;

public sealed class CatalogApiClient(HttpClient httpClient)
{
    public async Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        var categories = await httpClient.GetFromJsonAsync<IReadOnlyList<CategoryDto>>("/categories", cancellationToken);
        return categories ?? [];
    }

    public async Task<IReadOnlyList<ProductDto>> GetProductsAsync(
        Guid? categoryId = null,
        bool? isActive = true,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new List<string>
        {
            $"page={page}",
            $"pageSize={pageSize}"
        };

        if (categoryId is not null)
        {
            query.Add($"categoryId={categoryId}");
        }

        if (isActive is not null)
        {
            query.Add($"isActive={isActive.Value}");
        }

        var products = await httpClient.GetFromJsonAsync<IReadOnlyList<ProductDto>>(
            $"/products?{string.Join('&', query)}", cancellationToken);
        return products ?? [];
    }

    public async Task<ProductDto?> GetProductAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.GetAsync($"/products/{id:D}", cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<ProductDto>(cancellationToken);
    }
}
