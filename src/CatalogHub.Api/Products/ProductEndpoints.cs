using CatalogHub.Application.Common;
using CatalogHub.Application.Products;

using Microsoft.AspNetCore.Http.HttpResults;

namespace CatalogHub.Api.Products;

public static class ProductEndpoints
{
    private const string Route = "/products";

    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(Route);

        group.MapPost("/", CreateProductAsync);
        group.MapGet("/{id:guid}", GetProductByIdAsync);
        group.MapGet("/", ListProductsAsync);
        group.MapPut("/{id:guid}", UpdateProductAsync);
        group.MapDelete("/{id:guid}", DeleteProductAsync);

        return app;
    }

    private static async Task<Created<ProductResponse>> CreateProductAsync(
        CreateProductCommand command,
        CreateProductHandler handler,
        CancellationToken cancellationToken)
    {
        var product = await handler.HandleAsync(command, cancellationToken);

        return TypedResults.Created($"{Route}/{product.Id}", product);
    }

    private static async Task<Results<Ok<ProductResponse>, NotFound>> GetProductByIdAsync(
        Guid id,
        GetProductByIdHandler handler,
        CancellationToken cancellationToken)
    {
        var product = await handler.HandleAsync(id, cancellationToken);

        return product is null ? TypedResults.NotFound() : TypedResults.Ok(product);
    }

    private static async Task<Ok<PagedResponse<ProductResponse>>> ListProductsAsync(
        [AsParameters] ListProductsQuery query,
        ListProductsHandler handler,
        CancellationToken cancellationToken)
    {
        var products = await handler.HandleAsync(query, cancellationToken);

        return TypedResults.Ok(products);
    }

    private static async Task<Results<Ok<ProductResponse>, NotFound>> UpdateProductAsync(
        Guid id,
        UpdateProductCommand command,
        UpdateProductHandler handler,
        CancellationToken cancellationToken)
    {
        var product = await handler.HandleAsync(id, command, cancellationToken);

        return product is null ? TypedResults.NotFound() : TypedResults.Ok(product);
    }

    private static async Task<Results<NoContent, NotFound>> DeleteProductAsync(
        Guid id,
        DeleteProductHandler handler,
        CancellationToken cancellationToken)
    {
        var deleted = await handler.HandleAsync(id, cancellationToken);

        return deleted ? TypedResults.NoContent() : TypedResults.NotFound();
    }
}
