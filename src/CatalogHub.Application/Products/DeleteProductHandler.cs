namespace CatalogHub.Application.Products;

public sealed class DeleteProductHandler(IProductRepository productRepository)
{
    public async Task<bool> HandleAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken);

        if (product is null)
        {
            return false;
        }

        await productRepository.DeleteAsync(product, cancellationToken);

        return true;
    }
}
