using CatalogHub.Domain.Products;

namespace CatalogHub.Application.Products;

public sealed class CreateProductHandler(IProductRepository productRepository)
{
    public async Task<Guid> HandleAsync(CreateProductCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var sku = string.IsNullOrWhiteSpace(command.Sku) ? Sku.Generate() : Sku.Create(command.Sku);

        if (await productRepository.ExistsBySkuAsync(sku, cancellationToken))
        {
            throw new InvalidOperationException($"A product with SKU '{sku.Value}' already exists.");
        }

        var product = Product.Create(sku, command.Name, command.Description, command.Price, command.Stock);

        await productRepository.AddAsync(product, cancellationToken);

        return product.Id;
    }
}
