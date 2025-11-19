using BookStore.Domain.Entities;
using BookStore.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Catalog.Features.Authors.DeleteAuthor;

public class DeleteAuthorRepository
{
    private readonly BookStoreDbContext _context;

    public DeleteAuthorRepository(BookStoreDbContext context)
    {
        _context = context;
    }

    internal async Task<Author?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.Authors
            .IgnoreQueryFilters() // Ignora o filtro de soft delete para buscar autores deletados também
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    internal async Task<Author> SoftDeleteAsync(Author author, CancellationToken cancellationToken)
    {
        author.IsDeleted = true;
        author.DeletedAt = DateTime.UtcNow;
        author.DeletedBy = "system"; // TODO: implementar contexto de usuário

        _context.Authors.Update(author);
        await _context.SaveChangesAsync(cancellationToken);
        return author;
    }

    internal async Task<bool> ExistsByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.Authors
            .IgnoreQueryFilters() // Verifica existência incluindo deletados
            .AnyAsync(a => a.Id == id, cancellationToken);
    }

    internal async Task<bool> HasPublishedBooksAsync(int authorId, CancellationToken cancellationToken)
    {
        return await _context.Books
            .AnyAsync(b => b.AuthorId == authorId && !b.IsDeleted, cancellationToken);
    }
}
