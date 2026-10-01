using FluentValidation;

namespace Search.Application.SearchDocuments.Commands.IndexProduct;

public sealed record IndexProductCommand(
    Guid ProductId,
    string Name,
    string Description,
    string Category,
    decimal Price,
    bool InStock);

public sealed class IndexProductValidator : AbstractValidator<IndexProductCommand>
{
    public IndexProductValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
    }
}
