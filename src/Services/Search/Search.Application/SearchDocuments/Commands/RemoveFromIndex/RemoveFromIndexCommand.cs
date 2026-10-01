using FluentValidation;

namespace Search.Application.SearchDocuments.Commands.RemoveFromIndex;

public sealed record RemoveFromIndexCommand(Guid ProductId);

public sealed class RemoveFromIndexValidator : AbstractValidator<RemoveFromIndexCommand>
{
    public RemoveFromIndexValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
    }
}
