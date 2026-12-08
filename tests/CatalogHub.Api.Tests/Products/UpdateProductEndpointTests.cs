using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

using CatalogHub.Application.Products;

namespace CatalogHub.Api.Tests.Products;

public sealed class UpdateProductEndpointTests(CatalogHubApiFactory factory) : IClassFixture<CatalogHubApiFactory>
{
    private const string ProductsUrl = "/products";

    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Put_WithValidData_ReturnsUpdatedProduct()
    {
        var createCommand = new CreateProductCommand("HW-5001", "Rodger Dodger", null, 79.90m, 4);
        var created = await _client.PostAsJsonAsync(ProductsUrl, createCommand);
        var updateCommand = new UpdateProductCommand("Rodger Dodger 2.0", "Updated casting.", 89.90m, 6);

        var response = await _client.PutAsJsonAsync(created.Headers.Location, updateCommand);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var stored = await _client.GetFromJsonAsync<ProductResponse>(created.Headers.Location);

        Assert.NotNull(stored);
        Assert.Equal("Rodger Dodger 2.0", stored.Name);
        Assert.Equal("Updated casting.", stored.Description);
        Assert.Equal(89.90m, stored.Price);
        Assert.Equal(6, stored.Stock);
        Assert.NotNull(stored.UpdatedAt);
    }

    [Fact]
    public async Task Put_WithUnknownId_ReturnsNotFound()
    {
        var command = new UpdateProductCommand("Twin Mill", null, 99.90m, 1);

        var response = await _client.PutAsJsonAsync($"{ProductsUrl}/{Guid.NewGuid()}", command);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Put_WithInvalidPrice_ReturnsBadRequest()
    {
        var createCommand = new CreateProductCommand("HW-5002", "Bone Shaker", null, 59.90m, 2);
        var created = await _client.PostAsJsonAsync(ProductsUrl, createCommand);
        var updateCommand = new UpdateProductCommand("Bone Shaker", null, -1m, 2);

        var response = await _client.PutAsJsonAsync(created.Headers.Location, updateCommand);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal("request.invalid", body.GetProperty("code").GetString());
    }
}
