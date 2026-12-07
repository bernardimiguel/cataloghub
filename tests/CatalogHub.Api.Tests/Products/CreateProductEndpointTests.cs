using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

using CatalogHub.Application.Products;

namespace CatalogHub.Api.Tests.Products;

public sealed class CreateProductEndpointTests(CatalogHubApiFactory factory) : IClassFixture<CatalogHubApiFactory>
{
    private const string ProductsUrl = "/products";

    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Post_WithValidProduct_ReturnsCreated()
    {
        var command = new CreateProductCommand("HW-1001", "Custom Camaro", null, 199.90m, 3);

        var response = await _client.PostAsJsonAsync(ProductsUrl, command);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
    }

    [Fact]
    public async Task Post_WithExistingSku_ReturnsConflict()
    {
        var command = new CreateProductCommand("HW-1002", "Twin Mill", null, 99.90m, 1);
        await _client.PostAsJsonAsync(ProductsUrl, command);

        var response = await _client.PostAsJsonAsync(ProductsUrl, command);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal("product.duplicate_sku", body.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Post_WithNegativePrice_ReturnsBadRequest()
    {
        var command = new CreateProductCommand("HW-1003", "Bone Shaker", null, -1m, 1);

        var response = await _client.PostAsJsonAsync(ProductsUrl, command);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Post_WithoutSku_ReturnsGeneratedSku()
    {
        var command = new CreateProductCommand(null, "Deora", null, 59.90m, 2);

        var response = await _client.PostAsJsonAsync(ProductsUrl, command);

        var product = await response.Content.ReadFromJsonAsync<ProductResponse>();

        Assert.NotNull(product);
        Assert.False(string.IsNullOrWhiteSpace(product.Sku));
    }
}
