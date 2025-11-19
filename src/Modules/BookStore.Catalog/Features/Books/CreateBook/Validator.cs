using FluentValidation;

namespace BookStore.Catalog.Features.Books.CreateBook;

public class CreateBookCommandValidator : AbstractValidator<CreateBookCommand>
{
    public CreateBookCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Book title is required")
            .MaximumLength(300)
            .WithMessage("Book title cannot exceed 300 characters")
            .MinimumLength(1)
            .WithMessage("Book title must have at least 1 character");

        RuleFor(x => x.ISBN)
            .NotEmpty()
            .WithMessage("ISBN is required")
            .Must(BeValidISBN)
            .WithMessage("Invalid ISBN format. Must be ISBN-10 or ISBN-13");

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .WithMessage("Price must be greater than zero")
            .LessThanOrEqualTo(999999.99m)
            .WithMessage("Price cannot exceed 999,999.99");

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Stock cannot be negative");

        RuleFor(x => x.PublishedDate)
            .LessThanOrEqualTo(DateTime.Today.AddYears(1))
            .WithMessage("Published date cannot be more than 1 year in the future")
            .When(x => x.PublishedDate.HasValue);

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .WithMessage("Description cannot exceed 1000 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        RuleFor(x => x.AuthorId)
            .GreaterThan(0)
            .WithMessage("Valid Author ID is required");
    }

    private bool BeValidISBN(string isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            return false;

        // Remove hífens e espaços
        var cleanISBN = isbn.Replace("-", "").Replace(" ", "").ToUpperInvariant();

        // ISBN-13: deve começar com 978 ou 979 e ter 13 dígitos
        if (cleanISBN.Length == 13 && (cleanISBN.StartsWith("978") || cleanISBN.StartsWith("979")))
        {
            return cleanISBN.All(c => char.IsDigit(c));
        }

        // ISBN-10: deve ter 10 caracteres (9 dígitos + 1 dígito de verificação que pode ser X)
        if (cleanISBN.Length == 10)
        {
            return cleanISBN.Take(9).All(char.IsDigit) &&
                   (char.IsDigit(cleanISBN[9]) || cleanISBN[9] == 'X');
        }

        return false;
    }
}
