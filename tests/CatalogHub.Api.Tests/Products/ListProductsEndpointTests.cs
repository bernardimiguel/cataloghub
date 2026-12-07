using System.Net;
using System.Net.Http.Json;

using CatalogHub.Application.Common;
using CatalogHub.Application.Products;

namespace CatalogHub.Api.Tests.Products;

public sealed class ListProductsEndpointTests(CatalogHubApiFactory factory) : IClassFixture<CatalogHubApiFactory>
{
    private const string ProductsUrl = "/products";

    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Get_WithPageAndPageSize_ReturnsRequestedPage()
    {
        await CreateProductAsync("HW-4001", "Bone Shaker");
        await CreateProductAsync("HW-4002", "Deora");
        await CreateProductAsync("HW-4003", "Twin Mill");

        var response = await _client.GetAsync($"{ProductsUrl}?page=2&pageSize=2");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var page = await response.Content.ReadFromJsonAsync<PagedResponse<ProductResponse>>();

        Assert.NotNull(page);
        Assert.Equal(3, page.TotalCount);

        var product = Assert.Single(page.Items);

        Assert.Equal("Twin Mill", product.Name);
    }

    [Fact]
    public async Task Get_WithPageSizeAboveMax_ReturnsBadRequest()
    {
        var response = await _client.GetAsync($"{ProductsUrl}?pageSize=101");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task CreateProductAsync(string sku, string name)
    {
        var command = new CreateProductCommand(sku, name, null, 9.90m, 1);
        var response = await _client.PostAsJsonAsync(ProductsUrl, command);

        response.EnsureSuccessStatusCode();
    }
}
