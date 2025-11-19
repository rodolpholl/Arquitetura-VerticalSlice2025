using BookStore.Domain.Common;
using Cortex.Mediator.Queries;

namespace BookStore.Catalog.Features.Authors.GetAuthorById;

public record GetAuthorByIdQuery(int Id) : IQuery<Result<GetAuthorByIdResponse>>;
