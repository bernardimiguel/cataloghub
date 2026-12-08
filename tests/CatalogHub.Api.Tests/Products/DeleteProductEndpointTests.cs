using System.Net;
using System.Net.Http.Json;

using CatalogHub.Application.Products;

namespace CatalogHub.Api.Tests.Products;

public sealed class DeleteProductEndpointTests(CatalogHubApiFactory factory) : IClassFixture<CatalogHubApiFactory>
{
    private const string ProductsUrl = "/products";

    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Delete_WithExistingId_ReturnsNoContent()
    {
        var command = new CreateProductCommand("HW-6001", "Sharkruiser", null, 49.90m, 2);
        var created = await _client.PostAsJsonAsync(ProductsUrl, command);

        var response = await _client.DeleteAsync(created.Headers.Location);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var deleted = await _client.GetAsync(created.Headers.Location);

        Assert.Equal(HttpStatusCode.NotFound, deleted.StatusCode);
    }

    [Fact]
    public async Task Delete_WithUnknownId_ReturnsNotFound()
    {
        var response = await _client.DeleteAsync($"{ProductsUrl}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
