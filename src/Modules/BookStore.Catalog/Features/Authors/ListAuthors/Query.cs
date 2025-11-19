using BookStore.Domain.Common;
using Cortex.Mediator.Queries;

namespace BookStore.Catalog.Features.Authors.ListAuthors;

public record ListAuthorsQuery(
    string? Filter = null,
    int Page = 1,
    int PageSize = 10
) : IQuery<Result<ListAuthorsResponse>>;
