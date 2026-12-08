namespace CatalogHub.Application.Products;

public sealed record UpdateProductCommand(string Name, string? Description, decimal Price, int Stock);
