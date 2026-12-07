using CatalogHub.Application.Common;

namespace CatalogHub.Application.Products;

public sealed record ListProductsQuery(int Page = Pagination.FirstPage, int PageSize = Pagination.DefaultPageSize);
