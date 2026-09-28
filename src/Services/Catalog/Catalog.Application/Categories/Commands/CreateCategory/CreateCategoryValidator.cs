using FluentValidation;

namespace Catalog.Application.Categories.Commands.CreateCategory;

public sealed class CreateCategoryValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryValidator() => RuleFor(c => c.Name).NotEmpty().MaximumLength(100);
}
