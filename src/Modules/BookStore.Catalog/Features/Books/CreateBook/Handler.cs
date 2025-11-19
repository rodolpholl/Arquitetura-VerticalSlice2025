using BookStore.Domain.Common;
using BookStore.Domain.Entities;
using BookStore.Domain.ValueObjects;
using Cortex.Mediator.Commands;
using Microsoft.Extensions.Logging;

namespace BookStore.Catalog.Features.Books.CreateBook;

public class CreateBookHandler(
    CreateBookRepository repository,
    ILogger<CreateBookHandler> logger) : ICommandHandler<CreateBookCommand, Result<CreateBookResponse>>
{
    public async Task<Result<CreateBookResponse>> Handle(CreateBookCommand command, CancellationToken cancellationToken)
    {
        logger.LogInformation("Creating book with title: {BookTitle}", command.Title);

        try
        {
            // Verifica se o ISBN já existe
            if (await repository.ExistsByISBNAsync(command.ISBN, cancellationToken))
            {
                logger.LogWarning("Book with ISBN {ISBN} already exists", command.ISBN);
                return Result<CreateBookResponse>.Conflict("A book with this ISBN already exists");
            }

            // Verifica se o autor existe
            if (!await repository.AuthorExistsAsync(command.AuthorId, cancellationToken))
            {
                logger.LogWarning("Author with ID {AuthorId} not found", command.AuthorId);
                return Result<CreateBookResponse>.NotFound($"Author with ID {command.AuthorId} not found");
            }

            // Criar value objects
            var isbn = ISBN.Create(command.ISBN);
            var price = Money.Create(command.Price, "BRL");

            // Criar entidade
            var book = new Book
            {
                Title = command.Title.Trim(),
                ISBN = isbn,
                Price = price,
                Stock = command.Stock,
                PublishedDate = command.PublishedDate,
                Description = string.IsNullOrWhiteSpace(command.Description) ? null : command.Description.Trim(),
                AuthorId = command.AuthorId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "system" // TODO: Implementar contexto de usuário
            };

            // Persistir
            var createdBook = await repository.CreateAsync(book, cancellationToken);

            logger.LogInformation("Book created successfully with ID: {BookId}", createdBook.Id);

            // Mapear para response
            var response = new CreateBookResponse(
                Id: createdBook.Id,
                Title: createdBook.Title,
                ISBN: createdBook.ISBN.Value,
                Price: createdBook.Price.Amount,
                Currency: createdBook.Price.Currency,
                Stock: createdBook.Stock,
                PublishedDate: createdBook.PublishedDate,
                Description: createdBook.Description,
                AuthorId: createdBook.AuthorId,
                AuthorName: createdBook.Author?.Name ?? "Unknown",
                IsAvailable: createdBook.IsAvailable,
                IsPublished: createdBook.IsPublished,
                IsNewRelease: createdBook.IsNewRelease,
                CreatedAt: createdBook.CreatedAt,
                UpdatedAt: createdBook.UpdatedAt,
                CreatedBy: createdBook.CreatedBy,
                UpdatedBy: createdBook.UpdatedBy
            );

            return Result<CreateBookResponse>.Success(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating book with title: {BookTitle}", command.Title);
            return Result<CreateBookResponse>.Failure("An error occurred while creating the book");
        }
    }
}
