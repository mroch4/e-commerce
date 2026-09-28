using Inventory.Application.Common.Interfaces;
using Inventory.Application.Common.Options;
using Inventory.Infrastructure.Persistence;
using Inventory.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Inventory.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInventoryInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("InventoryDb") ?? "Data Source=inventory.db";

        services.AddSingleton<IInventoryDbConnectionFactory>(new InventoryDbConnectionFactory(connectionString));
        services.AddScoped<IInventoryRepository, InventoryRepository>();

        services.Configure<InventoryOptions>(configuration.GetSection(InventoryOptions.SectionName));

        return services;
    }
}
