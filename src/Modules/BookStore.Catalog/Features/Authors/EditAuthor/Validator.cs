using System;
using FluentValidation;

namespace BookStore.Catalog.Features.Authors.EditAuthor
{
    public class EditAuthorCommandValidator : AbstractValidator<EditAuthorCommand>
    {
        public EditAuthorCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Valid Author ID is required");

            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Author name is required")
                .MaximumLength(200)
                .WithMessage("Author name cannot exceed 200 characters")
                .MinimumLength(2)
                .WithMessage("Author name must have at least 2 characters");

            RuleFor(x => x.Biography)
                .MaximumLength(2000)
                .WithMessage("Biography cannot exceed 2000 characters")
                .When(x => !string.IsNullOrWhiteSpace(x.Biography));

            RuleFor(x => x.BirthDate)
                .LessThan(DateTime.Today)
                .WithMessage("Birth date must be in the past")
                .GreaterThan(new DateTime(1800, 1, 1))
                .WithMessage("Birth date seems invalid (too old)")
                .When(x => x.BirthDate.HasValue);

            RuleFor(x => x.Nationality)
                .MaximumLength(100)
                .WithMessage("Nationality cannot exceed 100 characters")
                .When(x => !string.IsNullOrWhiteSpace(x.Nationality));
        }
    }
}
