using CatalogHub.Application.Products;

namespace CatalogHub.Application.Tests.Products;

public sealed class CreateProductHandlerTests
{
    private const string ValidSku = "HW-1968";
    private const string ValidName = "Sample Product";
    private const string ValidDescription = "This is a sample product.";
    private const decimal ValidPrice = 19.99m;
    private const int ValidStock = 100;

    private readonly FakeProductRepository _repository = new();
    private readonly CreateProductHandler _handler;

    public CreateProductHandlerTests()
    {
        _handler = new CreateProductHandler(_repository);
    }

    [Fact]
    public async Task HandleAsync_WithValidCommand_AddsProduct()
    {
        var command = new CreateProductCommand(ValidSku, ValidName, ValidDescription, ValidPrice, ValidStock);

        var productId = await _handler.HandleAsync(command);

        var product = Assert.Single(_repository.Products);
        Assert.Equal(productId, product.Id);
        Assert.Equal(ValidSku, product.Sku.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task HandleAsync_WithoutSku_GeneratesSku(string? sku)
    {
        var command = new CreateProductCommand(sku, ValidName, ValidDescription, ValidPrice, ValidStock);

        await _handler.HandleAsync(command);

        var product = Assert.Single(_repository.Products);
        Assert.False(string.IsNullOrWhiteSpace(product.Sku.Value));
    }

    [Fact]
    public async Task HandleAsync_WithExistingSku_ThrowsDuplicateSkuException()
    {
        var command = new CreateProductCommand(ValidSku, ValidName, ValidDescription, ValidPrice, ValidStock);
        await _handler.HandleAsync(command);

        var exception = await Assert.ThrowsAsync<DuplicateSkuException>(() => _handler.HandleAsync(command));

        Assert.Equal(ValidSku, exception.Sku);
        Assert.Single(_repository.Products);
    }

    [Fact]
    public async Task HandleAsync_WithNullCommand_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _handler.HandleAsync(null!));
    }
}
