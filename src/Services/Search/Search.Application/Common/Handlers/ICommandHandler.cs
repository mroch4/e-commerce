namespace Search.Application.Common.Handlers;

/// <summary>
/// Plain command/query handler contracts (no mediator indirection - Search follows
/// Inventory's lead as a second plain-handler CQRS service, contrasting with the
/// MediatR pattern used elsewhere in the repo).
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
