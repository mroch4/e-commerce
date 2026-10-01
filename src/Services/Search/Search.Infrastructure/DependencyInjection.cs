using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Search.Application.Common.Interfaces;
using Search.Application.Common.Options;
using Search.Infrastructure.Persistence;
using Search.Infrastructure.Repositories;

namespace Search.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddSearchInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SearchDb") ?? "Data Source=search.db";

        services.AddSingleton<ISearchDbConnectionFactory>(new SearchDbConnectionFactory(connectionString));
        services.AddScoped<ISearchRepository, SearchRepository>();

        services.Configure<SearchOptions>(configuration.GetSection(SearchOptions.SectionName));

        return services;
    }
}
