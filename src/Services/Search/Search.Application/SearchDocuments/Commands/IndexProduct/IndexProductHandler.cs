using FluentValidation;
using Search.Application.Common.Handlers;
using Search.Application.Common.Interfaces;
using Search.Domain.Entities;

namespace Search.Application.SearchDocuments.Commands.IndexProduct;

/// <summary>
/// Upserts the denormalized search document for a product. Idempotent: creates the
/// document on first use, updates it on subsequent calls (e.g. re-indexing after a
/// Catalog.ProductUpdated event).
/// </summary>
public sealed class IndexProductHandler(
    ISearchRepository repository,
    IValidator<IndexProductCommand> validator)
    : ICommandHandler<IndexProductCommand>
{
    public async Task HandleAsync(IndexProductCommand command, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(command, cancellationToken);

        var existing = await repository.GetByProductIdAsync(command.ProductId, cancellationToken);
        var now = DateTimeOffset.UtcNow;

        if (existing is null)
        {
            var document = ProductSearchDocument.Create(
                command.ProductId, command.Name, command.Description, command.Category, command.Price, command.InStock, now);

            await repository.UpsertAsync(document, cancellationToken);
            return;
        }

        existing.Update(command.Name, command.Description, command.Category, command.Price, command.InStock, now);
        await repository.UpsertAsync(existing, cancellationToken);
    }
}
