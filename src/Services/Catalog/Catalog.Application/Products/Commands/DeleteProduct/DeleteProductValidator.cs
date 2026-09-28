using FluentValidation;

namespace Catalog.Application.Products.Commands.DeleteProduct;

public sealed class DeleteProductValidator : AbstractValidator<DeleteProductCommand>
{
    public DeleteProductValidator() => RuleFor(c => c.Id).NotEmpty();
}
