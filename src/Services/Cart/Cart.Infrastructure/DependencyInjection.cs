using Cart.Application.Common.Interfaces;
using Cart.Application.Common.Options;
using Cart.Infrastructure.Persistence;
using Cart.Infrastructure.Repositories;
using Cart.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Cart.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCartInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<CartDbContext>((sp, options) =>
        {
            var connectionString = sp.GetRequiredService<IConfiguration>().GetConnectionString("CartDb")
                ?? "Data Source=cart.db";

            options.UseSqlite(connectionString);
        });

        services.AddScoped<ICartDbContext>(sp => sp.GetRequiredService<CartDbContext>());
        services.AddScoped<ICartRepository, CartRepository>();

        services.Configure<CartOptions>(configuration.GetSection(CartOptions.SectionName));
        services.AddHostedService<CartExpirationCleanupService>();

        return services;
    }
}
