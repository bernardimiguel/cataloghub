namespace CatalogHub.Application.Products;

public sealed class UpdateProductHandler(IProductRepository productRepository)
{
    public async Task<ProductResponse?> HandleAsync(Guid id, UpdateProductCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var product = await productRepository.GetByIdAsync(id, cancellationToken);

        if (product is null)
        {
            return null;
        }

        product.Update(command.Name, command.Description, command.Price, command.Stock);

        await productRepository.UpdateAsync(product, cancellationToken);

        return ProductResponse.FromProduct(product);
    }
}
