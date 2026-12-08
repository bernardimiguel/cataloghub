using CatalogHub.Application.Products;
using CatalogHub.Domain.Products;

namespace CatalogHub.Application.Tests.Products;

internal sealed class FakeProductRepository : IProductRepository
{
    private readonly List<Product> _products = [];

    public IReadOnlyList<Product> Products => _products;

    public Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        _products.Add(product);

        return Task.CompletedTask;
    }

    public Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Product product, CancellationToken cancellationToken = default)
    {
        _products.Remove(product);

        return Task.CompletedTask;
    }

    public Task<bool> ExistsBySkuAsync(Sku sku, CancellationToken cancellationToken = default)
    {
        var exists = _products.Any(product => product.Sku == sku);

        return Task.FromResult(exists);
    }

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = _products.FirstOrDefault(product => product.Id == id);

        return Task.FromResult(product);
    }

    public Task<IReadOnlyList<Product>> ListAsync(int skip, int take, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Product> products = _products
            .OrderBy(product => product.Name)
            .ThenBy(product => product.Id)
            .Skip(skip)
            .Take(take)
            .ToList();

        return Task.FromResult(products);
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_products.Count);
    }
}
