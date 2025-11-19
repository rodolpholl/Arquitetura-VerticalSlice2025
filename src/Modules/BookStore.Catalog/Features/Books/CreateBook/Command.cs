using BookStore.Domain.Common;
using Cortex.Mediator.Commands;

namespace BookStore.Catalog.Features.Books.CreateBook;

public record CreateBookCommand(
    string Title,
    string ISBN,
    decimal Price,
    int Stock,
    DateTime? PublishedDate,
    string? Description,
    int AuthorId
) : ICommand<Result<CreateBookResponse>>;
