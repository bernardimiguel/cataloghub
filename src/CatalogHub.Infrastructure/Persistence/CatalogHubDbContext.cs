using CatalogHub.Domain.Products;

using Microsoft.EntityFrameworkCore;

namespace CatalogHub.Infrastructure.Persistence;

public sealed class CatalogHubDbContext(DbContextOptions<CatalogHubDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CatalogHubDbContext).Assembly);
    }
}
