using FluentValidation;

namespace Search.Application.SearchDocuments.Queries.SearchProducts;

public sealed record SearchProductsQuery(string QueryText, int Page, int PageSize);

public sealed class SearchProductsValidator : AbstractValidator<SearchProductsQuery>
{
    public SearchProductsValidator()
    {
        RuleFor(x => x.QueryText).NotEmpty();
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
