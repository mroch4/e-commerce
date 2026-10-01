using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Search.Application.Common.Handlers;
using Search.Application.SearchDocuments;
using Search.Application.SearchDocuments.Commands.IndexProduct;
using Search.Application.SearchDocuments.Commands.RemoveFromIndex;
using Search.Application.SearchDocuments.Queries.SearchProducts;

namespace Search.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddSearchApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining(typeof(DependencyInjection));

        services.AddScoped<ICommandHandler<IndexProductCommand>, IndexProductHandler>();
        services.AddScoped<ICommandHandler<RemoveFromIndexCommand>, RemoveFromIndexHandler>();
        services.AddScoped<IQueryHandler<SearchProductsQuery, IReadOnlyList<ProductSearchDocumentDto>>, SearchProductsHandler>();

        return services;
    }
}
