namespace CatalogHub.Application.Products;

public sealed class GetProductByIdHandler(IProductRepository productRepository)
{
    public async Task<ProductResponse?> HandleAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken);

        return product is null ? null : ProductResponse.FromProduct(product);
    }
}
