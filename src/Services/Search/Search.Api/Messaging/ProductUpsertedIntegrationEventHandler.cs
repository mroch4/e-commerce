using eCommerce.Contracts.IntegrationEvents;
using Search.Application.Common.Handlers;
using Search.Application.SearchDocuments.Commands.IndexProduct;

namespace Search.Api.Messaging;

/// <summary>
/// Wolverine message handler: reacts to Catalog creating/updating/reactivating a product by
/// upserting the corresponding denormalized search document.
/// </summary>
public sealed class ProductUpsertedIntegrationEventHandler(ICommandHandler<IndexProductCommand> handler)
{
    public Task Handle(ProductUpsertedIntegrationEvent message, CancellationToken cancellationToken) =>
        handler.HandleAsync(
            new IndexProductCommand(
                message.ProductId,
                message.Name,
                message.Description,
                message.Category,
                message.Price,
                message.IsActive),
            cancellationToken);
}
