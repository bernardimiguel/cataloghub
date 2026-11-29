using CatalogHub.Domain.Common;

namespace CatalogHub.Domain.Tests.Common;

public sealed class EntityTests
{
    [Fact]
    public void Constructor_WhenCalled_GeneratesId()
    {
        var entity = new TestEntity();

        Assert.NotEqual(Guid.Empty, entity.Id);
    }

    [Fact]
    public void Equals_WithSameInstance_ReturnsTrue()
    {
        var entity = new TestEntity();

        Assert.True(entity.Equals(entity));
    }

    [Fact]
    public void Equals_WithDifferentId_ReturnsFalse()
    {
        var entity = new TestEntity();
        var otherEntity = new TestEntity();

        Assert.False(entity.Equals(otherEntity));
    }

    [Fact]
    public void Equals_WithNull_ReturnsFalse()
    {
        var entity = new TestEntity();

        Assert.False(entity.Equals(null));
    }

    [Fact]
    public void Equals_WithNonEntityObject_ReturnsFalse()
    {
        var entity = new TestEntity();

        Assert.False(entity.Equals(new object()));
    }

    private sealed class TestEntity : Entity
    {
    }
}
