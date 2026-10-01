using FluentValidation;
using Search.Application.Common.Handlers;
using Search.Application.Common.Interfaces;

namespace Search.Application.SearchDocuments.Commands.RemoveFromIndex;

public sealed class RemoveFromIndexHandler(
    ISearchRepository repository,
    IValidator<RemoveFromIndexCommand> validator)
    : ICommandHandler<RemoveFromIndexCommand>
{
    public async Task HandleAsync(RemoveFromIndexCommand command, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(command, cancellationToken);

        await repository.DeleteAsync(command.ProductId, cancellationToken);
    }
}
