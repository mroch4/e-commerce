namespace Inventory.Application.Common.Handlers;

/// <summary>
/// Plain command handler contract (no mediator indirection - Inventory intentionally
/// forgoes MediatR to contrast with the CQRS pattern used elsewhere in the repo).
/// </summary>
public interface ICommandHandler<in TCommand>
{
    Task HandleAsync(TCommand command, CancellationToken cancellationToken);
}

public interface ICommandHandler<in TCommand, TResult>
{
    Task<TResult> HandleAsync(TCommand command, CancellationToken cancellationToken);
}

public interface IQueryHandler<in TQuery, TResult>
{
    Task<TResult> HandleAsync(TQuery query, CancellationToken cancellationToken);
}
