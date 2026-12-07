using CatalogHub.Application.Common;

namespace CatalogHub.Application.Products;

public sealed class ListProductsHandler(IProductRepository productRepository)
{
    public async Task<PagedResponse<ProductResponse>> HandleAsync(ListProductsQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentOutOfRangeException.ThrowIfLessThan(query.Page, Pagination.FirstPage);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(query.PageSize);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(query.PageSize, Pagination.MaxPageSize);

        var skip = (query.Page - Pagination.FirstPage) * query.PageSize;
        var products = await productRepository.ListAsync(skip, query.PageSize, cancellationToken);
        var totalCount = await productRepository.CountAsync(cancellationToken);

        var items = products.Select(ProductResponse.FromProduct).ToList();

        return new PagedResponse<ProductResponse>(items, query.Page, query.PageSize, totalCount);
    }
}
