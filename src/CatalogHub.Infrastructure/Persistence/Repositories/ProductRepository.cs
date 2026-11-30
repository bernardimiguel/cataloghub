using CatalogHub.Application.Products;
using CatalogHub.Domain.Products;

using Microsoft.EntityFrameworkCore;

namespace CatalogHub.Infrastructure.Persistence.Repositories;

internal sealed class ProductRepository(CatalogHubDbContext dbContext) : IProductRepository
{
    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        dbContext.Products.Add(product);

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> ExistsBySkuAsync(Sku sku, CancellationToken cancellationToken = default)
    {
        return dbContext.Products.AnyAsync(product => product.Sku == sku, cancellationToken);
    }
}
