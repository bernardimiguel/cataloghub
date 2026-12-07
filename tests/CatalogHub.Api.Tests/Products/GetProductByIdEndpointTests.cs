using System.Net;
using System.Net.Http.Json;

using CatalogHub.Application.Products;

namespace CatalogHub.Api.Tests.Products;

public sealed class GetProductByIdEndpointTests(CatalogHubApiFactory factory) : IClassFixture<CatalogHubApiFactory>
{
    private const string ProductsUrl = "/products";

    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Get_WithExistingId_ReturnsProduct()
    {
        var command = new CreateProductCommand("HW-3001", "Rodger Dodger", null, 79.90m, 4);
        var created = await _client.PostAsJsonAsync(ProductsUrl, command);

        var response = await _client.GetAsync(created.Headers.Location);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var product = await response.Content.ReadFromJsonAsync<ProductResponse>();

        Assert.NotNull(product);
        Assert.Equal("HW-3001", product.Sku);
    }

    [Fact]
    public async Task Get_WithUnknownId_ReturnsNotFound()
    {
        var response = await _client.GetAsync($"{ProductsUrl}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
