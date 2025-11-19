using BookStore.Domain.Entities;
using BookStore.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Catalog.Features.Authors.ListAuthors;

public class ListAuthorsRepository
{
    private readonly BookStoreDbContext _context;

    public ListAuthorsRepository(BookStoreDbContext context)
    {
        _context = context;
    }

    internal async Task<(IEnumerable<Author> Items, int TotalCount)> GetAuthorsAsync(
        ListAuthorsQuery query,
        CancellationToken cancellationToken)
    {
        var queryable = _context.Authors.AsQueryable();

        // Aplicar filtro geral (busca em Name, Biography e Nationality)
        if (!string.IsNullOrWhiteSpace(query.Filter))
        {
            var filter = query.Filter.Trim();
            queryable = queryable.Where(a =>
                a.Name.Contains(filter) ||
                (a.Biography != null && a.Biography.Contains(filter)) ||
                (a.Nationality != null && a.Nationality.Contains(filter))
            );
        }

        // Contar total antes da paginação
        var totalCount = await queryable.CountAsync(cancellationToken);

        // Aplicar ordenação e paginação
        var items = await queryable
            .OrderBy(a => a.Name) // Ordenação padrão por nome
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}
