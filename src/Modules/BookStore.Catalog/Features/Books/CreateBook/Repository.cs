using BookStore.Domain.Entities;
using BookStore.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Catalog.Features.Books.CreateBook;

public class CreateBookRepository(BookStoreDbContext context)
{
    internal async Task<Book> CreateAsync(Book book, CancellationToken cancellationToken)
    {
        context.Books.Add(book);
        await context.SaveChangesAsync(cancellationToken);
        
        // Carrega o autor para retornar no response
        await context.Entry(book)
            .Reference(b => b.Author)
            .LoadAsync(cancellationToken);
        
        return book;
    }

    internal async Task<bool> ExistsByISBNAsync(string isbn, CancellationToken cancellationToken)
    {
        var cleanISBN = isbn.Replace("-", "").Replace(" ", "").ToUpperInvariant();
        return await context.Books
            .AnyAsync(b => b.ISBN.Value == cleanISBN, cancellationToken);
    }

    internal async Task<bool> AuthorExistsAsync(int authorId, CancellationToken cancellationToken)
    {
        return await context.Authors
            .AnyAsync(a => a.Id == authorId && !a.IsDeleted, cancellationToken);
    }
}
