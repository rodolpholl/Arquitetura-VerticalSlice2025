using BookStore.Domain.Entities;
using BookStore.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Catalog.Features.Authors.EditAuthor;

public class EditAuthorRepository
{
    private readonly BookStoreDbContext _context;

    public EditAuthorRepository(BookStoreDbContext context)
    {
        _context = context;
    }

    internal async Task<Author?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.Authors
            .Include(a => a.Books)
            .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted, cancellationToken);
    }

    internal async Task<Author> UpdateAsync(Author author, CancellationToken cancellationToken)
    {
        _context.Authors.Update(author);
        await _context.SaveChangesAsync(cancellationToken);
        return author;
    }

    internal async Task<bool> ExistsByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.Authors.AnyAsync(a => a.Id == id && !a.IsDeleted, cancellationToken);
    }
}

