
using BookStore.Domain.Entities;
using BookStore.Infrastructure.Database;

namespace BookStore.Catalog.Features.Authors.CreateAuthor;

public class CreateAuthorRepository(BookStoreDbContext context)
{
    internal async Task<Author> CreateAsync(Author author, CancellationToken cancellationToken)
    {
        context.Authors.Add(author);
        await context.SaveChangesAsync();
        return author;
    }


    internal async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken)
    => context.Authors.Any(author => author.Name.ToLower().Equals(name.ToLower()));
}

