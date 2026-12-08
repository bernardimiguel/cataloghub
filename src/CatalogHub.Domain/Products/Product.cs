using CatalogHub.Domain.Common;

namespace CatalogHub.Domain.Products;

public sealed class Product : Entity
{
    public const int MaxNameLength = 100;

    public Sku Sku { get; private set; }

    public string Name { get; private set; }

    public string? Description { get; private set; }

    public decimal Price { get; private set; }

    public int Stock { get; private set; }

    public static Product Create(Sku sku, string name, string? description, decimal price, int stock)
    {
        ArgumentNullException.ThrowIfNull(sku);

        var normalizedName = NormalizeName(name);
        var normalizedDescription = NormalizeDescription(description);
        ValidatePrice(price);
        ValidateStock(stock);

        return new Product(sku, normalizedName, normalizedDescription, price, stock);
    }

    public void Update(string name, string? description, decimal price, int stock)
    {
        var normalizedName = NormalizeName(name);
        var normalizedDescription = NormalizeDescription(description);
        ValidatePrice(price);
        ValidateStock(stock);

        Name = normalizedName;
        Description = normalizedDescription;
        Price = price;
        Stock = stock;
    }

    private Product(Sku sku, string name, string? description, decimal price, int stock)
    {
        Sku = sku;
        Name = name;
        Description = description;
        Price = price;
        Stock = stock;
    }

    private static string NormalizeName(string name)
    {
        ArgumentNullException.ThrowIfNull(name);

        var normalizedName = name.Trim();

        if (normalizedName.Length == 0)
        {
            throw new ArgumentException("Product name cannot be empty.", nameof(name));
        }

        if (normalizedName.Length > MaxNameLength)
        {
            throw new ArgumentException($"Product name cannot exceed {MaxNameLength} characters.", nameof(name));
        }

        return normalizedName;
    }

    private static string? NormalizeDescription(string? description)
    {
        return string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }

    private static void ValidatePrice(decimal price)
    {
        if (price <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Product price cannot be zero or negative.");
        }
    }

    private static void ValidateStock(int stock)
    {
        if (stock < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(stock), "Product stock cannot be negative.");
        }
    }
}
