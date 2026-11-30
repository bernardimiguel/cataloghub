using CatalogHub.Application.Products;
using CatalogHub.Infrastructure.Persistence;
using CatalogHub.Infrastructure.Persistence.Interceptors;
using CatalogHub.Infrastructure.Persistence.Repositories;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CatalogHub.Infrastructure;

public static class DependencyInjection
{
    private const string ConnectionStringName = "CatalogHub";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException($"Connection string '{ConnectionStringName}' is not configured.");

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<AuditInterceptor>();

        services.AddDbContext<CatalogHubDbContext>((serviceProvider, options) =>
            options
                .UseSqlServer(connectionString)
                .AddInterceptors(serviceProvider.GetRequiredService<AuditInterceptor>()));

        services.AddScoped<IProductRepository, ProductRepository>();

        return services;
    }
}
