using CatalogHub.Domain.Products;

namespace CatalogHub.Application.Products;

public interface IProductRepository
{
    Task<bool> ExistsBySkuAsync(Sku sku, CancellationToken cancellationToken = default);

    Task AddAsync(Product product, CancellationToken cancellationToken = default);

    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
