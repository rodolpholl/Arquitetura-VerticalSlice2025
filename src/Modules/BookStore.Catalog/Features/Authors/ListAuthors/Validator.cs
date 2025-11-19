using FluentValidation;

namespace BookStore.Catalog.Features.Authors.ListAuthors;

public class ListAuthorsQueryValidator : AbstractValidator<ListAuthorsQuery>
{
    public ListAuthorsQueryValidator()
    {
        RuleFor(x => x.Filter)
            .MaximumLength(200)
            .WithMessage("Filter cannot exceed 200 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Filter));

        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage("Page must be greater than 0");

        RuleFor(x => x.PageSize)
            .GreaterThan(0)
            .WithMessage("PageSize must be greater than 0")
            .LessThanOrEqualTo(100)
            .WithMessage("PageSize cannot exceed 100");
    }
}
