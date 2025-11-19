using BookStore.Domain.Entities;
using BookStore.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Catalog.Features.Authors.GetAuthorById;

public class GetAuthorByIdRepository(BookStoreDbContext context)
{

    internal Task<Author?> GetAuthorByIdAsync(int authorId, CancellationToken cancellationToken)
    => context.Authors.SingleOrDefaultAsync(x => x.Id.Equals(authorId));
}
