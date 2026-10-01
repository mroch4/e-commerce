using eCommerce.Contracts.IntegrationEvents;
using Search.Application.Common.Handlers;
using Search.Application.SearchDocuments.Commands.RemoveFromIndex;

namespace Search.Api.Messaging;

/// <summary>
/// Wolverine message handler: reacts to Catalog deactivating a product by removing the
/// corresponding document from the search index.
/// </summary>
public sealed class ProductRemovedFromCatalogIntegrationEventHandler(ICommandHandler<RemoveFromIndexCommand> handler)
{
    public Task Handle(ProductRemovedFromCatalogIntegrationEvent message, CancellationToken cancellationToken) =>
        handler.HandleAsync(new RemoveFromIndexCommand(message.ProductId), cancellationToken);
}
