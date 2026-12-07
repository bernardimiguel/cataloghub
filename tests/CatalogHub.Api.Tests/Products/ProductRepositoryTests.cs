using CatalogHub.Application.Products;
using CatalogHub.Domain.Products;

using Microsoft.Extensions.DependencyInjection;

namespace CatalogHub.Api.Tests.Products;

public sealed class ProductRepositoryTests(CatalogHubApiFactory factory) : IClassFixture<CatalogHubApiFactory>
{
    [Fact]
    public async Task AddAsync_WithDuplicateSku_ThrowsDuplicateSkuException()
    {
        var sku = Sku.Create("HW-2001");

        using (var firstScope = factory.Services.CreateScope())
        {
            var firstRepository = firstScope.ServiceProvider.GetRequiredService<IProductRepository>();
            await firstRepository.AddAsync(Product.Create(sku, "Twin Mill", null, 99.90m, 1));
        }

        using var secondScope = factory.Services.CreateScope();
        var secondRepository = secondScope.ServiceProvider.GetRequiredService<IProductRepository>();
        var duplicate = Product.Create(sku, "Twin Mill II", null, 89.90m, 1);

        var exception = await Assert.ThrowsAsync<DuplicateSkuException>(() => secondRepository.AddAsync(duplicate));

        Assert.Equal(sku.Value, exception.Sku);
    }
}
