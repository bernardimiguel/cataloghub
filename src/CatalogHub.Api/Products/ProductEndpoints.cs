using CatalogHub.Application.Products;

using Microsoft.AspNetCore.Http.HttpResults;

namespace CatalogHub.Api.Products;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/products");

        group.MapPost("/", CreateProductAsync);

        return app;
    }

    private static async Task<Created<Guid>> CreateProductAsync(
        CreateProductCommand command,
        CreateProductHandler handler,
        CancellationToken cancellationToken)
    {
        var id = await handler.HandleAsync(command, cancellationToken);

        return TypedResults.Created($"/products/{id}", id);
    }
}
