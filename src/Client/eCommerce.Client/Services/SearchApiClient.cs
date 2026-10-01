using System.Net.Http.Json;
using System.Web;
using eCommerce.Client.Services.Models;

namespace eCommerce.Client.Services;

public sealed class SearchApiClient(HttpClient httpClient)
{
    public async Task<IReadOnlyList<ProductSearchDocumentDto>> SearchAsync(
        string query,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var encodedQuery = HttpUtility.UrlEncode(query);
        var results = await httpClient.GetFromJsonAsync<IReadOnlyList<ProductSearchDocumentDto>>(
            $"/search?q={encodedQuery}&page={page}&pageSize={pageSize}", cancellationToken);
        return results ?? [];
    }
}
